namespace Csharp14.SystemsMemory.AsyncMemory;

public interface IPacket : IDisposable
{
    int ByteLength { get; }

    string PayloadText { get; }
}
