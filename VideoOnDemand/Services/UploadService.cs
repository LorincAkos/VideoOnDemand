using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using VideoOnDemand.Models.DTOs.Upload;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class UploadService(
        IUploadRepository uploadRepository,
        IMediaAssetRepository mediaAssetRepository,
        IVideoPathService pathService) : IUploadService
    {
        private const int MaxChunkSize = 10 * 1024 * 1024;
        private static readonly HashSet<string> AllowedVideoExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".mp4",
                ".mkv",
                ".mov",
                ".avi",
                ".webm"
            };

        private static readonly ConcurrentDictionary<int, SemaphoreSlim> UploadLocks = new();

        public async Task<UploadSessionDto> CreateAsync(CreateUploadDto dto, CancellationToken ct)
        {
            string? fileName = Path.GetFileName(dto.FileName);

            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName.Length > 255 ||
                dto.FileSize <= 0 ||
                dto.ChunkSize != MaxChunkSize ||
                dto.TotalChunks <= 0 ||
                dto.TotalChunks != Math.Ceiling((double)dto.FileSize / dto.ChunkSize))
            {
                throw new ArgumentException("Invalid upload metadata.");
            }

            string extension = Path.GetExtension(dto.FileName);
            if (!AllowedVideoExtensions.Contains(extension))
            {
                throw new ArgumentException("Unsupported or missing video extension.");
            }

            if (!await mediaAssetRepository.ExistsAsync(dto.MediaAssetId, ct))
            {
                throw new KeyNotFoundException("Media asset not found.");
            }

            UploadSessionEntity entity = new()
            {
                FileName = Path.GetFileName(dto.FileName),
                FileSize = dto.FileSize,
                ChunkSize = dto.ChunkSize,
                TotalChunks = dto.TotalChunks,
                MediaAssetId = dto.MediaAssetId,
            };

            await uploadRepository.AddAsync(entity, ct);

            return ToDto(entity);
        }

        public async Task<UploadSessionDto?> GetAsync(int uploadId, CancellationToken ct)
        {
            UploadSessionEntity? entity = await uploadRepository.GetAsync(uploadId, ct);

            return entity is null ? null : ToDto(entity);
        }

        public async Task<UploadSessionDto?> GetByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct)
        {
            UploadSessionEntity? entity = await uploadRepository.GetByMediaAssetIdAsync(mediaAssetId, ct);

            return entity is null ? null : ToDto(entity);
        }
        public async Task UploadChunkAsync(int uploadId, int index, Stream content, CancellationToken ct)
        {
            SemaphoreSlim uploadLock = GetLock(uploadId);

            await uploadLock.WaitAsync(ct);

            try
            {
                UploadSessionEntity session = await uploadRepository.GetAsync(uploadId, ct)
                    ?? throw new KeyNotFoundException("Upload session not found.");

                if (session.Status != UploadStatus.Uploading)
                {
                    throw new InvalidOperationException("Upload is not accepting chunks.");
                }

                if (index < 0 || index >= session.TotalChunks)
                {
                    throw new ArgumentException("Invalid chunk index.");
                }

                long offset = index * session.ChunkSize;
                long expectedSize = Math.Min(session.ChunkSize, session.FileSize - offset);

                string folder = pathService.GetTempDirectory(uploadId);
                Directory.CreateDirectory(folder);

                string chunkPath = Path.Combine(folder, $"{index:D8}.part");
                string stagingPath = Path.Combine(folder, $"{index:D8}.{Guid.NewGuid():N}.tmp");

                try
                {
                    string hash = await WriteStagedChunkAsync(
                        content, stagingPath, expectedSize, ct);

                    UploadedChunkEntity? existing = session.Chunks
                        .FirstOrDefault(chunk => chunk.ChunkIndex == index);

                    if (existing is not null)
                    {
                        if (existing.Size != expectedSize || existing.Sha256 != hash)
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

                    if (File.Exists(chunkPath))
                    {
                        await using FileStream input = File.OpenRead(chunkPath);
                        string existingHash = Convert.ToHexString(
                            await SHA256.HashDataAsync(input, ct));

                        if (existingHash != hash)
                        {
                            throw new InvalidOperationException(
                                "Existing chunk content differs.");
                        }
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
                        ct);
                }
                finally
                {
                    File.Delete(stagingPath);
                }
            }
            finally
            {
                uploadLock.Release();
            }
        }

        public async Task<int> CompleteAsync(int uploadId, CancellationToken ct)
        {
            SemaphoreSlim uploadLock = GetLock(uploadId);

            await uploadLock.WaitAsync(ct);

            try
            {
                UploadSessionEntity session = await uploadRepository.GetAsync(uploadId, ct)
                    ?? throw new KeyNotFoundException("Upload session not found.");

                if (session.Status == UploadStatus.Completed)
                {
                    return session.MediaAssetId;
                }

                if (session.Status != UploadStatus.Uploading)
                {
                    throw new InvalidOperationException("Upload cannot be completed.");
                }

                if (session.Chunks.Count != session.TotalChunks)
                {
                    throw new InvalidOperationException("Some chunks are missing.");
                }

                //MediaAssetEntity mediaAsset = session.MediaAsset
                //    ?? throw new KeyNotFoundException("Media asset not found.");

                string folder = pathService.GetTempDirectory(uploadId);
                string extension = Path.GetExtension(session.FileName);
                string outputPath = pathService.GetRawPath(session.MediaAsset, extension);
                string stagingPath = Path.Combine(pathService.GetTempDirectory(uploadId), "original.assembling");

                Directory.CreateDirectory(pathService.GetRawDirectory(session.MediaAsset));

                try
                {
                    await AssembleVerifiedChunksAsync(session, folder, stagingPath, ct);

                    if (File.Exists(outputPath))
                    {
                        // A previous attempt may have moved the file before saving completion.
                        string stagedHash = await ComputeFileHashAsync(stagingPath, ct);
                        string existingHash = await ComputeFileHashAsync(outputPath, ct);

                        if (stagedHash != existingHash)
                        {
                            throw new InvalidOperationException(
                                "The existing output file differs from this upload.");
                        }
                    }
                    else
                    {
                        File.Move(stagingPath, outputPath);
                    }
                }
                finally
                {
                    File.Delete(stagingPath);
                }

                await uploadRepository.CompleteUploadAsync(uploadId, extension, ct);

                TryDeleteUploadFolder(folder);

                return session.MediaAssetId;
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
                UploadedChunks = [.. session.Chunks
                    .Select(x => x.ChunkIndex)
                    .OrderBy(x => x)]
            };
        }

        private static async Task<string> WriteStagedChunkAsync(Stream content, string stagingPath, long expectedSize, CancellationToken ct)
        {
            await using (FileStream output = new(
                stagingPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await content.CopyToAsync(output, ct);
            }

            await using FileStream input = File.OpenRead(stagingPath);

            if (input.Length != expectedSize)
            {
                throw new ArgumentException("Chunk size does not match.");
            }

            return Convert.ToHexString(await SHA256.HashDataAsync(input, ct));
        }

        private static async Task AssembleVerifiedChunksAsync(UploadSessionEntity session, string folder, string stagingPath, CancellationToken ct)
        {
            Dictionary<int, UploadedChunkEntity> chunksByIndex =
                session.Chunks.ToDictionary(chunk => chunk.ChunkIndex);

            await using FileStream output = new(
                stagingPath, FileMode.Create, FileAccess.Write, FileShare.None);

            for (int index = 0; index < session.TotalChunks; index++)
            {
                string chunkPath = Path.Combine(folder, $"{index:D8}.part");

                if (!chunksByIndex.TryGetValue(index, out UploadedChunkEntity? chunk) ||
                    !File.Exists(chunkPath))
                {
                    throw new InvalidOperationException($"Chunk {index} is missing.");
                }

                await using FileStream input = File.OpenRead(chunkPath);

                if (input.Length != chunk.Size)
                {
                    throw new InvalidOperationException($"Chunk {index} has invalid size.");
                }

                string hash = Convert.ToHexString(await SHA256.HashDataAsync(input, ct));

                if (hash != chunk.Sha256)
                {
                    throw new InvalidOperationException($"Chunk {index} failed verification.");
                }

                input.Position = 0;
                await input.CopyToAsync(output, ct);
            }

            if (output.Position != session.FileSize)
            {
                throw new InvalidOperationException("Assembled file has incorrect size.");
            }
        }

        private static async Task<string> ComputeFileHashAsync(string path, CancellationToken ct)
        {
            await using FileStream input = File.OpenRead(path);
            return Convert.ToHexString(await SHA256.HashDataAsync(input, ct));
        }

        private static void TryDeleteUploadFolder(string folder)
        {
            try
            {
                if (Directory.Exists(folder))
                {
                    Directory.Delete(folder, recursive: true);
                }
            }
            catch (IOException)
            {
                // Temporary files can be cleaned up later.
            }
            catch (UnauthorizedAccessException)
            {
                // Temporary files can be cleaned up later.
            }
        }
    }
}
