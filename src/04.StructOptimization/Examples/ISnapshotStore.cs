namespace Csharp14.SystemsMemory.StructOptimization.Examples;

public interface ISnapshotStore
{
    void Publish(TelemetrySnapshot snapshot);
    TelemetrySnapshot Read();
}
