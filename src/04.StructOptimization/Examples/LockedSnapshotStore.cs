using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp14.SystemsMemory.StructOptimization.Examples
{
    public sealed class LockedSnapshotStore : ISnapshotStore
    {
        private readonly object _gate = new();
        private TelemetrySnapshot _current;

        public void Publish(TelemetrySnapshot snapshot)
        {
            lock (_gate)
            {
                _current = snapshot;
            }
        }

        public TelemetrySnapshot Read()
        {
            lock (_gate)
            {
                return _current;
            }
        }
    }
}
