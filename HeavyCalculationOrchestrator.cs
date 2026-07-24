using System.Diagnostics;
using System.Runtime.CompilerServices;
using MockHardWork;
namespace HeavyCalc;

public static class HeavyCalculationOrchestrator
{
    private static readonly Stopwatch sw = new();
    private static readonly int N = 5000;
    public static void SynchroThread()
    {
        // 1. Обычный цикл (однопоточный)
        sw.Restart();
        long resultSeq = 0;

        for (int i = 0; i < N; i++)
        {
            resultSeq += HardWork.DoWork(i);
        }

        sw.Stop();
        Console.WriteLine($"Обычный цикл:{sw.ElapsedMilliseconds,4} мс | результат = {resultSeq}");
    }

    public static void LinqThread()
    {
        // 2. LINQ (однопоточный)
        sw.Restart();
        long resultLinq = Enumerable.Range(0, N)
            .Sum(i => HardWork.DoWork(i));
        sw.Stop();
        Console.WriteLine($"LINQ (последоват.): {sw.ElapsedMilliseconds,4} мс | результат = {resultLinq}");

    }

    public static void ParallelThreads()
    {
        // 3. Parallel.For (параллельный цикл)
        sw.Restart();
        long totalParallel = 0;
        object lockObj = new();

        Parallel.For(0, N, i =>
        {
            long local = HardWork.DoWork(i);
            lock (lockObj)
                totalParallel += local;
        });

        sw.Stop();
        Console.WriteLine($"Parallel.For:{sw.ElapsedMilliseconds,4} мс | результат = {totalParallel}");
    }


    public static void TaskThreads()
    {
        // 4. Task с ручным разбиением на чанки
        sw.Restart();

        int cores = Environment.ProcessorCount;
        int chunkSize = (N + cores - 1) / cores;

        var tasks = new Task<long>[cores];
        long totalResult = 0;

        for (int t = 0; t < cores; t++)
        {
            int start = t * chunkSize;
            int end = Math.Min(start + chunkSize, N);

            tasks[t] = Task.Run(() =>
            {
                long localSum = 0;
                for (int i = start; i < end; i++)
                {
                    localSum += HardWork.DoWork(i);
                }
                return localSum;
            });
        }

        var results = Task.WhenAll(tasks).Result;

        foreach (var r in results)
        {
            Interlocked.Add(ref totalResult, r);
        }

        sw.Stop();
        Console.WriteLine($"Task (чанки):{sw.ElapsedMilliseconds,4} мс | результат = {totalResult}");
    }

}