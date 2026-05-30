namespace Csharp14.SystemsMemory.AsyncMemory;

public static class DemoRunner
{
    public static async ValueTask RunDirectProcessingAsync(IPacketFormat format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(format);

        Console.WriteLine("== Direct processing ==");

        byte[] packetBytes = format.CreatePacket("HELLO ASYNC MEMORY");

        var transport = new PacketTransport(format);
        var processor = new PacketProcessor();

        using IPacket packet = await transport.ReceiveAsync(packetBytes, cancellationToken);

        Console.WriteLine($"Received packet: {packet.ByteLength} bytes");

        await processor.ProcessAsync(packet, cancellationToken);

        Console.WriteLine("Packet disposed after processing.");
    }

    public static async ValueTask RunQueuedProcessingAsync(IPacketFormat format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(format);

        Console.WriteLine("== Queued processing ==");

        var transport = new PacketTransport(format);
        using var queue = new PacketQueue();

        for (int packetNumber = 1; ; packetNumber++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            byte[] packetBytes = format.CreatePacket($"HELLO ASYNC MEMORY #{packetNumber}");

            IPacket? ownedPacket = await transport.ReceiveAsync(packetBytes, cancellationToken);
            try
            {
                Console.WriteLine($"Received packet #{packetNumber}: {ownedPacket.ByteLength} bytes");

                await queue.EnqueueAsync(ownedPacket, cancellationToken);

                ownedPacket = null;
            }
            finally
            {
                ownedPacket?.Dispose();
            }
            await queue.ProcessNextAsync(cancellationToken);
        }
    }
}
