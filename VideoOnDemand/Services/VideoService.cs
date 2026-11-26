using Application.Constants;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using VideoOnDemand.Models;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class VideoService(IMediaFileService mediaFileService, IMediaAssetRepository mediaAssetRepository, IVideoPathService videoPathService) : IVideoService
    {
        public HlsFileResult GetHlsFile(int mediaAssetId, string? path, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(path))
                path = HlsConstants.MasterPlaylistFileName;

            MediaAssetEntity? mediaAsset = mediaAssetRepository.GetAsync(mediaAssetId, ct).Result;
            if (mediaAsset is null)
            {
                return new()
                {
                    Success = false,
                    Error = "Not found"
                };
            }

            string fullPath = Path.Combine(videoPathService.GetHlsDirectory(mediaAsset), path);

            if (!mediaFileService.IsFileExist(fullPath))
            {
                return new()
                {
                    Success = false,
                    Error = "Not found"
                };
            }

            return new()
            {
                Success = true,
                FullPath = fullPath,
                ContentType = GetContentType(fullPath)
            };
        }

        private static string GetContentType(string fullPath)
        {
            string extension = Path.GetExtension(fullPath).ToLowerInvariant();
            return extension switch
            {
                ".m3u8" => "application/vnd.apple.mpegurl",
                ".ts" => "video/mp2t",
                ".m4s" => "video/iso.segment",
                ".mp4" => "video/mp4",
                _ => "application/octet-stream"
            };
        }
    }
}
