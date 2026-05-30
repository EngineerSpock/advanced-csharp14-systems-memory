using Csharp14.SystemsMemory.StructOptimization.Examples;
using System.Threading;

public sealed class ReferenceSnapshotStore : ISnapshotStore
{
    private sealed class SnapshotBox
    {
        public readonly TelemetrySnapshot Value;

        public SnapshotBox(TelemetrySnapshot value)
        {
            Value = value;
        }
    }

    private SnapshotBox _current;

    public ReferenceSnapshotStore()
    {
        _current = new SnapshotBox(TelemetrySnapshot.Create(0));
    }

    public void Publish(TelemetrySnapshot snapshot)
    {
        SnapshotBox box = new SnapshotBox(snapshot);

        Interlocked.Exchange(ref _current, box);
    }

    public TelemetrySnapshot Read()
    {
        SnapshotBox box = Volatile.Read(ref _current);

        return box.Value;
    }    
}