using System.Diagnostics;

namespace Csharp14.SystemsMemory.StructOptimization.Examples;

public static class StructTearingDemo
{
    public static void Run()
    {
        Console.WriteLine("Run in Release x64 without the debugger attached.");
        Console.WriteLine();

        RunScenario("Unsynchronized struct field", new ReferenceSnapshotStore(), TimeSpan.FromSeconds(5));
    }

    private static void RunScenario(string title, ISnapshotStore store, TimeSpan maxDuration)
    {
        Console.WriteLine("== " + title + " ==");

        using var cts = new CancellationTokenSource();
        using var startSignal = new ManualResetEventSlim();
        CancellationToken token = cts.Token;

        long writes = 0;
        long reads = 0;

        Thread[] writers = new Thread[4];

        for (int i = 0; i < writers.Length; i++)
        {
            long sequence = i + 1;
            TelemetrySnapshot snapshot = TelemetrySnapshot.Create(sequence);

            writers[i] = new Thread(() =>
            {
                startSignal.Wait(token);

                while (!token.IsCancellationRequested)
                {
                    store.Publish(snapshot);
                    Interlocked.Increment(ref writes);
                }
            })
            {
                IsBackground = true
            };
        }

        Thread reader = new Thread(() =>
        {
            startSignal.Wait(token);

            Stopwatch stopwatch = Stopwatch.StartNew();

            while (!token.IsCancellationRequested)
            {
                TelemetrySnapshot snapshot = store.Read();
                Interlocked.Increment(ref reads);

                if (!snapshot.IsConsistent())
                {
                    Console.WriteLine("Torn snapshot detected:");
                    Console.WriteLine(snapshot);
                    cts.Cancel();
                    return;
                }

                if (stopwatch.Elapsed >= maxDuration)
                {
                    Console.WriteLine("No torn snapshot observed during the time limit.");
                    cts.Cancel();
                    return;
                }
            }
        })
        {
            IsBackground = true
        };

        foreach (Thread writer in writers)
        {
            writer.Start();
        }

        reader.Start();
        startSignal.Set();
        reader.Join();

        cts.Cancel();

        foreach (Thread writer in writers)
        {
            writer.Join();
        }

        Console.WriteLine($"Writes: {Interlocked.Read(ref writes):N0}");
        Console.WriteLine($"Reads:  {Interlocked.Read(ref reads):N0}");
        Console.WriteLine();
    }
}
