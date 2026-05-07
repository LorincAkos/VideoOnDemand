using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Repositories;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class VideoService(IVideoRepository videoRepository) : IVideoService
    {
        public HlsFileResult GetHlsFile(string videoId, string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                path = "master.m3u8";

            if (!videoRepository.IsValidPath(path))
            {
                return new()
                {
                    Success = false,
                    Error = "Invalid path"
                };
            }

            if (!videoRepository.IsFileExist(videoId, path))
            {
                return new()
                {
                    Success = false,
                    Error = "Not found"
                };
            }

            string fullPath = videoRepository.GetFullPath(videoId, path);

            return new()
            {
                Success = true,
                FullPath = fullPath,
                ContentType = GetContentType(fullPath)
            };
        }

        private static string GetContentType(string fullPath)
        {
            var extension = Path.GetExtension(fullPath).ToLowerInvariant();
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
