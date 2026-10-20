using System;
using System.Collections.Generic;
using System.Text;

namespace TranscodeWorker.Services.Interfaces
{
    internal interface ITranscodeService
    {
        Task ProcessAsync(int jobId, CancellationToken cancellationToken);
    }
}
