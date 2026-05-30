using System.Buffers.Binary;
using System.Text;

namespace Csharp14.SystemsMemory.AsyncMemory;

internal sealed class DemoPacketFormat : IPacketFormat
{
    private const int HeaderSize = 8;

    public byte[] CreatePacket(string payloadText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payloadText);

        byte[] payload = Encoding.UTF8.GetBytes(payloadText);

        byte[] packet = new byte[HeaderSize + payload.Length];

        packet[0] = (byte)'P';
        packet[1] = (byte)'K';
        packet[2] = (byte)'T';
        packet[3] = 1;

        BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(4, 4), payload.Length);

        payload.CopyTo(packet.AsSpan(HeaderSize));

        return packet;
    }

    public bool IsValid(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < HeaderSize)
            return false;

        if (bytes[0] != (byte)'P' ||
            bytes[1] != (byte)'K' ||
            bytes[2] != (byte)'T' ||
            bytes[3] != 1)
        {
            return false;
        }

        int payloadLength = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(4, 4));

        return bytes.Length == HeaderSize + payloadLength;
    }

    public string GetPayloadText(ReadOnlySpan<byte> bytes)
    {
        if (!IsValid(bytes))
            throw new InvalidOperationException("Invalid packet.");

        int payloadLength = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(4, 4));

        ReadOnlySpan<byte> payload = bytes.Slice(HeaderSize, payloadLength);

        return Encoding.UTF8.GetString(payload);
    }
}
