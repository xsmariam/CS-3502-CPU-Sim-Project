using CpuSchedulerConsole.Models;
using SimProcess = CpuSchedulerConsole.Models.Process;

namespace CpuSchedulerConsole;

public static class WorkloadGenerator
{
    public static List<SimProcess> GenerateCpuBound(int count, int seed)
    {
        ValidateCount(count);
        var random = new Random(seed);

        return Enumerable.Range(1, count)
            .Select(index => new SimProcess(
                $"P{index}",
                arrivalTime: random.Next(0, count),
                burstTime: random.Next(15, 31),
                priority: random.Next(1, 6)))
            .ToList();
    }

    public static List<SimProcess> GenerateIoBound(int count, int seed)
    {
        ValidateCount(count);
        var random = new Random(seed);

        // This project approximates I/O-bound processes with short CPU bursts.
        // It does not model blocked states or explicit I/O devices.
        return Enumerable.Range(1, count)
            .Select(index => new SimProcess(
                $"P{index}",
                arrivalTime: random.Next(0, count),
                burstTime: random.Next(1, 6),
                priority: random.Next(1, 6)))
            .ToList();
    }

    public static List<SimProcess> GenerateMixed(int count, int seed)
    {
        ValidateCount(count);
        var random = new Random(seed);
        var processes = new List<SimProcess>(count);

        for (int index = 1; index <= count; index++)
        {
            bool useShortBurst = random.NextDouble() < 0.5;
            int burstTime = useShortBurst
                ? random.Next(1, 6)
                : random.Next(15, 31);

            processes.Add(new SimProcess(
                $"P{index}",
                arrivalTime: random.Next(0, count),
                burstTime,
                priority: random.Next(1, 6)));
        }

        return processes;
    }

    public static List<SimProcess> CreateHandVerifiedWorkload() =>
    [
        new("P1", arrivalTime: 0, burstTime: 8, priority: 3),
        new("P2", arrivalTime: 1, burstTime: 4, priority: 1),
        new("P3", arrivalTime: 2, burstTime: 9, priority: 4),
        new("P4", arrivalTime: 3, burstTime: 5, priority: 2)
    ];

    private static void ValidateCount(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "Process count must be greater than zero.");
        }
    }
}