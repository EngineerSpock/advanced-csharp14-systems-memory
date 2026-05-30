using System.Buffers;

namespace Csharp14.SystemsMemory.AsyncMemory;

public sealed class ReceivedPacket : IPacket
{
    private readonly IMemoryOwner<byte> _owner;
    private readonly IPacketFormat _format;
    private readonly int _byteLength;
    private bool _disposed;

    public int ByteLength => _byteLength;

    public string PayloadText
    {
        get
        {
            return _format.GetPayloadText(GetBytes().Span);
        }
    }

    public ReceivedPacket(IMemoryOwner<byte> owner, int byteLength, IPacketFormat format)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(format);

        if (byteLength < 0 || byteLength > owner.Memory.Length)
            throw new ArgumentOutOfRangeException(nameof(byteLength));

        if (!format.IsValid(owner.Memory[..byteLength].Span))
            throw new InvalidOperationException("Invalid packet.");

        _owner = owner;
        _format = format;
        _byteLength = byteLength;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _owner.Dispose();
        _disposed = true;
    }

    private ReadOnlyMemory<byte> GetBytes()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        return _owner.Memory[.._byteLength];
    }
}
