using Csharp14.SystemsMemory.AsyncMemory;

using CancellationTokenSource cts = new();

Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cts.Cancel();

    Console.WriteLine();
    Console.WriteLine("Cancellation requested.");
};

IPacketFormat format = new DemoPacketFormat();

try
{
    await DemoRunner.RunDirectProcessingAsync(format, cts.Token);

    Console.WriteLine();

    await DemoRunner.RunQueuedProcessingAsync(format, cts.Token);
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    Console.WriteLine("Demo cancelled.");
}
