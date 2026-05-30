namespace Csharp14.SystemsMemory.AsyncMemory;

public interface IPacketFormat
{
    byte[] CreatePacket(string payloadText);

    bool IsValid(ReadOnlySpan<byte> bytes);

    string GetPayloadText(ReadOnlySpan<byte> bytes);
}
