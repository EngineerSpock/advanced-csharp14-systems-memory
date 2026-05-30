namespace Csharp14.SystemsMemory.AsyncMemory;

public sealed class PacketProcessor
{
    public async ValueTask ProcessAsync(IPacket packet, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(packet);

        await Task.Delay(10, cancellationToken);

        Console.WriteLine($"Processor: packet is valid, payload = \"{packet.PayloadText}\"");
    }
}
