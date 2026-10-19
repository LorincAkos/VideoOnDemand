using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IVideoPathService
    {
        public string GetTempDirectory(int uploadId);
        public string GetRawDirectory(int? movieId, int? episodeId);
        public string GetRawPath(int? movieId, int? episodeId, string extension);
        public string GetHlsDirectory(int? movieId, int? episodeId);
        public string GetMasterPlaylistPath(int? movieId, int? episodeId);
    }
}
