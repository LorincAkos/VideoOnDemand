using System;
using System.Collections.Generic;
using System.Text;

namespace TranscodeWorker.Services.Interfaces
{
    internal interface ITranscodeService
    {
        Task ExecutePendingAsync(CancellationToken cancellationToken);

        Task ExecuteSingleAsync(
            int mediaAssetId,
            bool isForced,
            CancellationToken cancellationToken);
    }
}
