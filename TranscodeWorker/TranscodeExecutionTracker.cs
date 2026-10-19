using System;
using System.Collections.Generic;
using System.Text;

namespace TranscodeWorker
{
    internal class TranscodeExecutionTracker
    {
        private readonly HashSet<int> _activeIds = [];
        private readonly object _lock = new();

        public bool TryStart(int mediaAssetId)
        {
            lock (_lock)
            {
                return _activeIds.Add(mediaAssetId);
            }
        }

        public void Complete(int mediaAssetId)
        {
            lock (_lock)
            {
                _activeIds.Remove(mediaAssetId);
            }
        }
    }
}
