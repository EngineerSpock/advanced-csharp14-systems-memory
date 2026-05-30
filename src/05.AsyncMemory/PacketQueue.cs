namespace Csharp14.SystemsMemory.AsyncMemory;

using System.Threading.Channels;

public sealed class PacketQueue : IDisposable
{
    private readonly Channel<IPacket> _packets = Channel.CreateBounded<IPacket>(
        new BoundedChannelOptions(capacity: 1)
        {
            SingleReader = true,
            SingleWriter = true
        });

    private readonly PacketProcessor _processor = new();

    public async ValueTask EnqueueAsync(IPacket packet, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(packet);

        await _packets.Writer.WriteAsync(packet, cancellationToken);

        Console.WriteLine("Packet enqueued; ownership moved to the queue.");
    }

    public async ValueTask ProcessNextAsync(CancellationToken cancellationToken)
    {
        if (!await _packets.Reader.WaitToReadAsync(cancellationToken))
            return;

        if (!_packets.Reader.TryRead(out IPacket? packet))
            return;

        using (packet)
        {
            Console.WriteLine("Queue processing started.");

            await _processor.ProcessAsync(packet, cancellationToken);

            Console.WriteLine("Queue disposed the packet.");
        }
    }

    public void Dispose()
    {
        while (_packets.Reader.TryRead(out IPacket? packet))
        {
            packet.Dispose();
        }
    }
}
