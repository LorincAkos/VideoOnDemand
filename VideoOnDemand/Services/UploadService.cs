using Lib.Services;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using VideoOnDemand.Models.DTOs.Upload;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;
using VideoOnDemand.Repositories;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class UploadService(
    IUploadRepository uploadRepository,
    IMediaAssetRepository mediaAssetRepository,
    VideoPathService pathService) : IUploadService
    {
        private const int MaxChunkSize = 10 * 1024 * 1024;

        // Prevent concurrent writes/completion for the same
        // upload within this application process.
        private static readonly ConcurrentDictionary<int, SemaphoreSlim>
            UploadLocks = new();

        public async Task<UploadSessionDto> CreateAsync(
            CreateUploadDto dto,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(dto.FileName) ||
                dto.FileName.Length > 255 ||
                dto.FileSize <= 0 ||
                dto.ChunkSize != MaxChunkSize ||
                dto.TotalChunks <= 0 ||
                dto.TotalChunks !=
                    (long)Math.Ceiling(
                        (double)dto.FileSize / dto.ChunkSize))
            {
                throw new ArgumentException(
                    "Invalid upload metadata.");
            }

            string extension = Path.GetExtension(dto.FileName);
            if (!IsExtensionAllowed(extension))
            {
                throw new ArgumentException(
                    "Unsupported or missing video extension.");
            }

            MediaAssetEntity? mediaAsset = await mediaAssetRepository.GetAsync(dto.MediaAssetId);
            if (mediaAsset is null)
            {
                throw new KeyNotFoundException("Media asset not found.");
            }

            UploadSessionEntity session = new()
            {
                FileName = Path.GetFileName(dto.FileName),
                FileSize = dto.FileSize,
                ChunkSize = dto.ChunkSize,
                TotalChunks = dto.TotalChunks,
                MediaAssetId = dto.MediaAssetId,
            };

            await uploadRepository.AddAsync(
                session,
                cancellationToken);

            return ToDto(session);
        }

        public async Task<UploadSessionDto?> GetAsync(
            int uploadId,
            CancellationToken cancellationToken)
        {
            UploadSessionEntity? session = await uploadRepository.GetAsync(
                uploadId,
                cancellationToken);

            return session is null ? null : ToDto(session);
        }

        public async Task UploadChunkAsync(
            int uploadId,
            int index,
            Stream content,
            CancellationToken cancellationToken)
        {
            SemaphoreSlim uploadLock = GetLock(uploadId);

            await uploadLock.WaitAsync(cancellationToken);

            try
            {
                UploadSessionEntity session = await uploadRepository.GetAsync(
                    uploadId,
                    cancellationToken)
                    ?? throw new KeyNotFoundException(
                        "Upload session not found.");

                if (session.Status != UploadStatus.Uploading)
                    throw new InvalidOperationException(
                        "Upload is not accepting chunks.");

                if (index < 0 || index >= session.TotalChunks)
                    throw new ArgumentException(
                        "Invalid chunk index.");

                long expectedSize = Math.Min(
                    session.ChunkSize,
                    session.FileSize -
                        (long)index * session.ChunkSize);

                string folder = pathService.GetTempDirectory(uploadId);

                Directory.CreateDirectory(folder);

                string chunkPath = Path.Combine(
                    folder,
                    $"{index:D8}.part");

                string stagingPath = Path.Combine(
                    folder,
                    $"{index:D8}.{Guid.NewGuid():N}.tmp");

                try
                {
                    // Save to a temporary file first so an
                    // interrupted request cannot create a
                    // seemingly complete .part file.
                    await using (FileStream output = new(
                        stagingPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                    {
                        await content.CopyToAsync(
                            output,
                            cancellationToken);
                    }

                    FileInfo info = new(stagingPath);

                    if (info.Length != expectedSize)
                        throw new ArgumentException(
                            "Chunk size does not match.");

                    string hash;

                    await using (FileStream input = File.OpenRead(
                        stagingPath))
                    {
                        byte[] bytes = await SHA256.HashDataAsync(
                            input,
                            cancellationToken);

                        hash = Convert.ToHexString(bytes);
                    }

                    UploadedChunkEntity? existing = session.Chunks
                        .FirstOrDefault(x => x.ChunkIndex == index);

                    if (existing is not null)
                    {
                        // A retry of the same chunk is safe.
                        if (existing.Size != expectedSize ||
                            existing.Sha256 != hash)
                        {
                            throw new InvalidOperationException(
                                "Chunk already exists with different content.");
                        }

                        if (!File.Exists(chunkPath))
                        {
                            File.Move(stagingPath, chunkPath);
                        }

                        return;
                    }

                    // Do not overwrite an existing part file.
                    // This also permits recovery when a prior
                    // request saved the file but not the DB row.
                    if (File.Exists(chunkPath))
                    {
                        await using FileStream existingFile =
                            File.OpenRead(chunkPath);

                        string existingHash = Convert.ToHexString(
                            await SHA256.HashDataAsync(
                                existingFile,
                                cancellationToken));

                        if (existingHash != hash)
                            throw new InvalidOperationException(
                                "Existing chunk content differs.");
                    }
                    else
                    {
                        File.Move(stagingPath, chunkPath);
                    }

                    await uploadRepository.AddChunkAsync(
                        new UploadedChunkEntity
                        {
                            UploadSessionId = uploadId,
                            ChunkIndex = index,
                            Size = expectedSize,
                            Sha256 = hash
                        },
                        cancellationToken);
                }
                finally
                {
                    if (File.Exists(stagingPath))
                        File.Delete(stagingPath);
                }
            }
            finally
            {
                uploadLock.Release();
            }
        }

        public async Task CompleteAsync(
            int uploadId,
            CancellationToken cancellationToken)
        {
            SemaphoreSlim uploadLock = GetLock(uploadId);

            await uploadLock.WaitAsync(cancellationToken);

            try
            {
                UploadSessionEntity session = await uploadRepository.GetAsync(
                    uploadId,
                    cancellationToken)
                    ?? throw new KeyNotFoundException(
                        "Upload session not found.");

                // Completion is idempotent.
                if (session.Status == UploadStatus.Completed)
                    return;

                if (session.Status != UploadStatus.Uploading)
                    throw new InvalidOperationException(
                        "Upload cannot be completed.");

                if (session.Chunks.Count != session.TotalChunks)
                    throw new InvalidOperationException(
                        "Some chunks are missing.");

                string folder = pathService.GetTempDirectory(uploadId);

                Directory.CreateDirectory(pathService.GetRawDirectory(session.MediaAsset.MovieId, session.MediaAsset.EpisodeId));

                // Use a server-generated filename.
                // The original extension is retained.
                string extension = Path.GetExtension(
                    session.FileName);

                string outputPath = pathService.GetRawPath(session.MediaAsset.MovieId, session.MediaAsset.EpisodeId, extension);

                string stagingPath = Path.Combine(
                    pathService.GetTempDirectory(uploadId),
                    "original.assembling");

                // A final file may already exist if the
                // previous completion reached File.Move()
                // but failed before updating the database.
                if (!File.Exists(outputPath))
                {
                    try
                    {
                        await using (FileStream output = new(
                            stagingPath,
                            FileMode.Create,
                            FileAccess.Write,
                            FileShare.None))
                        {
                            for (int i = 0; i < session.TotalChunks; i++)
                            {
                                string chunkPath = Path.Combine(
                                    folder,
                                    $"{i:D8}.part");

                                UploadedChunkEntity chunkRecord = session.Chunks
                                    .Single(x => x.ChunkIndex == i);

                                if (!File.Exists(chunkPath))
                                    throw new InvalidOperationException(
                                        $"Chunk {i} is missing.");

                                await using FileStream input =
                                    File.OpenRead(chunkPath);

                                if (input.Length != chunkRecord.Size)
                                    throw new InvalidOperationException(
                                        $"Chunk {i} has invalid size.");

                                string hash = Convert.ToHexString(
                                    await SHA256.HashDataAsync(
                                        input,
                                        cancellationToken));

                                if (hash != chunkRecord.Sha256)
                                    throw new InvalidOperationException(
                                        $"Chunk {i} failed verification.");

                                input.Position = 0;

                                await input.CopyToAsync(
                                    output,
                                    cancellationToken);
                            }
                        }

                        if (new FileInfo(stagingPath).Length
                            != session.FileSize)
                        {
                            throw new InvalidOperationException(
                                "Assembled file has incorrect size.");
                        }

                        File.Move(stagingPath, outputPath);
                    }
                    finally
                    {
                        if (File.Exists(stagingPath))
                            File.Delete(stagingPath);
                    }
                }

                if (new FileInfo(outputPath).Length
                    != session.FileSize)
                {
                    throw new InvalidOperationException(
                        "Completed file has incorrect size.");
                }

                var mediaAsset = await mediaAssetRepository.GetAsync(
                        session.MediaAssetId)
                        ?? throw new KeyNotFoundException("Media asset not found.");

                mediaAsset.OriginalExtension = Path.GetExtension(session.FileName);
                mediaAsset.Status = MediaAssetStatus.Uploaded;

                await mediaAssetRepository.UpdateAsync();

                await uploadRepository.UpdateStatusAsync(
                    uploadId,
                    UploadStatus.Completed,
                    cancellationToken);

                // Cleanup is best-effort. In a production
                // implementation, a cleanup worker should
                // also remove abandoned temporary folders.
                if (Directory.Exists(folder))
                {
                    try
                    {
                        Directory.Delete(folder, recursive: true);
                    }
                    catch (IOException)
                    {
                        // Cleanup can be retried later.
                    }
                }
            }
            finally
            {
                uploadLock.Release();
            }
        }

        private static SemaphoreSlim GetLock(int uploadId)
        {
            return UploadLocks.GetOrAdd(
                uploadId,
                _ => new SemaphoreSlim(1, 1));
        }

        private static UploadSessionDto ToDto(
            UploadSessionEntity session)
        {
            return new UploadSessionDto
            {
                UploadId = session.Id,
                FileName = session.FileName,
                FileSize = session.FileSize,
                ChunkSize = session.ChunkSize,
                TotalChunks = session.TotalChunks,
                Status = session.Status.ToString(),
                UploadedChunks = session.Chunks
                    .Select(x => x.ChunkIndex)
                    .OrderBy(x => x)
                    .ToList()
            };
        }

        private static bool IsExtensionAllowed(string extension)
        {
            string[] allowedExtensions =
                [".mp4", ".mkv", ".mov", ".avi", ".webm"];

            return allowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
        }
    }
}
