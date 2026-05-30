using System.Runtime.InteropServices;

namespace Csharp14.SystemsMemory.StructOptimization.Examples;

[StructLayout(LayoutKind.Sequential)]
public readonly struct TelemetrySnapshot
{
    public readonly long Sequence;
    public readonly long TempMilliCelsius;
    public readonly long PressurePascals;
    public readonly long HumidityPermille;
    public readonly long Rpm;
    public readonly long VoltageMillivolts;
    public readonly long TimestampTicks;
    public readonly long Checksum;

    private TelemetrySnapshot(
        long sequence,
        long tempMilliCelsius,
        long pressurePascals,
        long humidityPermille,
        long rpm,
        long voltageMillivolts,
        long timestampTicks,
        long checksum)
    {
        Sequence = sequence;
        TempMilliCelsius = tempMilliCelsius;
        PressurePascals = pressurePascals;
        HumidityPermille = humidityPermille;
        Rpm = rpm;
        VoltageMillivolts = voltageMillivolts;
        TimestampTicks = timestampTicks;
        Checksum = checksum;
    }

    public static TelemetrySnapshot Create(long sequence)
    {
        long tempMilliCelsius = 20_000 + sequence;
        long pressurePascals = 100_000 + sequence * 3;
        long humidityPermille = 400 + sequence % 100;
        long rpm = 1_000 + sequence * 7;
        long voltageMillivolts = 12_000 + sequence % 500;
        long timestampTicks = 638_000_000_000_000_000 + sequence;

        long checksum = CalculateChecksum(
            sequence,
            tempMilliCelsius,
            pressurePascals,
            humidityPermille,
            rpm,
            voltageMillivolts,
            timestampTicks);

        return new TelemetrySnapshot(
            sequence,
            tempMilliCelsius,
            pressurePascals,
            humidityPermille,
            rpm,
            voltageMillivolts,
            timestampTicks,
            checksum);
    }

    public bool IsConsistent()
    {
        return Checksum == CalculateChecksum(this);
    }

    private static long CalculateChecksum(TelemetrySnapshot snapshot)
    {
        return CalculateChecksum(
            snapshot.Sequence,
            snapshot.TempMilliCelsius,
            snapshot.PressurePascals,
            snapshot.HumidityPermille,
            snapshot.Rpm,
            snapshot.VoltageMillivolts,
            snapshot.TimestampTicks);
    }

    private static long CalculateChecksum(
        long sequence,
        long tempMilliCelsius,
        long pressurePascals,
        long humidityPermille,
        long rpm,
        long voltageMillivolts,
        long timestampTicks)
    {
        unchecked
        {
            long hash = 17;

            hash = hash * 31 + sequence;
            hash = hash * 31 + tempMilliCelsius;
            hash = hash * 31 + pressurePascals;
            hash = hash * 31 + humidityPermille;
            hash = hash * 31 + rpm;
            hash = hash * 31 + voltageMillivolts;
            hash = hash * 31 + timestampTicks;

            return hash;
        }
    }

    public override string ToString()
    {
        long expectedChecksum = CalculateChecksum(this);

        return
            $"Sequence={Sequence}, " +
            $"Temperature={TempMilliCelsius}, " +
            $"Pressure={PressurePascals}, " +
            $"Humidity={HumidityPermille}, " +
            $"Rpm={Rpm}, " +
            $"Voltage={VoltageMillivolts}, " +
            $"Timestamp={TimestampTicks}, \n" +
            $"Checksum={Checksum}, " +
            $"ExpectedChecksum={expectedChecksum}";
    }
}