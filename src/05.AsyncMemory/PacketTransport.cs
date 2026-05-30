using System.Buffers;

namespace Csharp14.SystemsMemory.AsyncMemory;

public sealed class PacketTransport
{
    private const int MaxPacketSize = 4096;

    private readonly IPacketFormat _format;

    public PacketTransport(IPacketFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);

        _format = format;
    }

    public async ValueTask<int> ReadIntoAsync(
        ReadOnlyMemory<byte> source,
        Memory<byte> destination,
        CancellationToken cancellationToken)
    {
        if (destination.Length < source.Length)
        {
            throw new ArgumentException("The destination buffer is too small.", nameof(destination));
        }

        await Task.Delay(250, cancellationToken);

        source.CopyTo(destination);

        return source.Length;
    }

    public async ValueTask<ReceivedPacket> ReceiveAsync(
        ReadOnlyMemory<byte> packetBytes,
        CancellationToken cancellationToken)
    {
        IMemoryOwner<byte> owner = MemoryPool<byte>.Shared.Rent(MaxPacketSize);

        try
        {
            int length = await ReadIntoAsync(packetBytes, owner.Memory[..MaxPacketSize], cancellationToken);

            return new ReceivedPacket(owner, length, _format);
        }
        catch
        {
            owner.Dispose();
            throw;
        }
    }
}
