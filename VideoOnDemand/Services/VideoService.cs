using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class VideoService(IVideoRepository videoRepository,IMediaAssetRepository mediaAssetRepository,IVideoPathService videoPathService) : IVideoService
    {
        public HlsFileResult GetHlsFile(int mediaAssetId, string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                path = "master.m3u8";

            //if (!videoRepository.IsValidPath(path))
            //{
            //    return new()
            //    {
            //        Success = false,
            //        Error = "Invalid path"
            //    };
            //}

            MediaAssetEntity? mediaAsset = mediaAssetRepository.GetAsync(mediaAssetId).Result;
            if (mediaAsset is null)
            {
                return new()
                {
                    Success = false,
                    Error = "Not found"
                };
            }

            var fullPath = Path.Combine(videoPathService.GetHlsDirectory(mediaAsset.MovieId, mediaAsset.EpisodeId),path);

            if (!videoRepository.IsFileExist(fullPath))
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
