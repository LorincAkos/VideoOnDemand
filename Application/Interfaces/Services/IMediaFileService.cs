using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IMediaFileService
    {
        void DeleteTemp(string path);
        void DeleteRaw(MediaAssetEntity mediaAsset);
        void DeleteHls(MediaAssetEntity mediaAsset);
        void DeleteAll(MediaAssetEntity mediaAsset);
    }
}
