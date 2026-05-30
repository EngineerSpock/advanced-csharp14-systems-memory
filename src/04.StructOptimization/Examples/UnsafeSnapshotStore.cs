namespace Csharp14.SystemsMemory.StructOptimization.Examples;

public sealed class UnsafeSnapshotStore : ISnapshotStore
{
    private TelemetrySnapshot _current;

    public void Publish(TelemetrySnapshot snapshot)
    {
        _current = snapshot;
    }

    public TelemetrySnapshot Read()
    {
        return _current;
    }
}
