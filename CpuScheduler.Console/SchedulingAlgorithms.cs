using CpuSchedulerConsole.Models;
using SimProcess = CpuSchedulerConsole.Models.Process;

namespace CpuSchedulerConsole;

/// <summary>
/// Implements the six CPU scheduling algorithms used by the simulator.
/// Priority scheduling treats a smaller priority number as a higher priority.
/// </summary>
public static class SchedulingAlgorithms
{
    public static List<SimProcess> RunFcfs(IEnumerable<SimProcess> processes)
    {
        List<SimProcess> scheduled = CloneAndValidate(processes)
            .OrderBy(process => process.ArrivalTime)
            .ThenBy(process => process.Id, StringComparer.Ordinal)
            .ToList();

        int currentTime = 0;

        foreach (SimProcess process in scheduled)
        {
            currentTime = Math.Max(currentTime, process.ArrivalTime);
            StartProcess(process, currentTime);
            currentTime += process.BurstTime;
            CompleteProcess(process, currentTime);
        }

        return OrderForOutput(scheduled);
    }

    public static List<SimProcess> RunSjf(IEnumerable<SimProcess> processes)
    {
        List<SimProcess> scheduled = CloneAndValidate(processes);
        int currentTime = 0;
        int completedCount = 0;

        while (completedCount < scheduled.Count)
        {
            SimProcess? next = scheduled
                .Where(process =>
                    process.RemainingTime > 0 &&
                    process.ArrivalTime <= currentTime)
                .OrderBy(process => process.BurstTime)
                .ThenBy(process => process.ArrivalTime)
                .ThenBy(process => process.Id, StringComparer.Ordinal)
                .FirstOrDefault();

            if (next is null)
            {
                currentTime = NextArrivalTime(scheduled, currentTime);
                continue;
            }

            StartProcess(next, currentTime);
            currentTime += next.BurstTime;
            CompleteProcess(next, currentTime);
            completedCount++;
        }

        return OrderForOutput(scheduled);
    }

    public static List<SimProcess> RunPriority(IEnumerable<SimProcess> processes)
    {
        List<SimProcess> scheduled = CloneAndValidate(processes);
        int currentTime = 0;
        int completedCount = 0;

        while (completedCount < scheduled.Count)
        {
            SimProcess? next = scheduled
                .Where(process =>
                    process.RemainingTime > 0 &&
                    process.ArrivalTime <= currentTime)
                .OrderBy(process => process.Priority)
                .ThenBy(process => process.ArrivalTime)
                .ThenBy(process => process.Id, StringComparer.Ordinal)
                .FirstOrDefault();

            if (next is null)
            {
                currentTime = NextArrivalTime(scheduled, currentTime);
                continue;
            }

            StartProcess(next, currentTime);
            currentTime += next.BurstTime;
            CompleteProcess(next, currentTime);
            completedCount++;
        }

        return OrderForOutput(scheduled);
    }

    public static List<SimProcess> RunRoundRobin(
        IEnumerable<SimProcess> processes,
        int timeQuantum)
    {
        if (timeQuantum <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(timeQuantum),
                "Time quantum must be greater than zero.");
        }

        List<SimProcess> scheduled = CloneAndValidate(processes)
            .OrderBy(process => process.ArrivalTime)
            .ThenBy(process => process.Id, StringComparer.Ordinal)
            .ToList();

        var readyQueue = new Queue<SimProcess>();
        int currentTime = 0;
        int nextProcessIndex = 0;
        int completedCount = 0;

        while (completedCount < scheduled.Count)
        {
            EnqueueArrivals(
                scheduled,
                readyQueue,
                ref nextProcessIndex,
                currentTime);

            if (readyQueue.Count == 0)
            {
                currentTime = scheduled[nextProcessIndex].ArrivalTime;
                continue;
            }

            SimProcess current = readyQueue.Dequeue();
            StartProcess(current, currentTime);

            int executionTime = Math.Min(timeQuantum, current.RemainingTime);
            current.RemainingTime -= executionTime;
            currentTime += executionTime;

            // Processes that arrive during the quantum enter the queue before
            // the current process is re-enqueued.
            EnqueueArrivals(
                scheduled,
                readyQueue,
                ref nextProcessIndex,
                currentTime);

            if (current.RemainingTime == 0)
            {
                CompleteProcess(current, currentTime);
                completedCount++;
            }
            else
            {
                readyQueue.Enqueue(current);
            }
        }

        return OrderForOutput(scheduled);
    }

    public static List<SimProcess> RunSrtf(IEnumerable<SimProcess> processes)
    {
        List<SimProcess> scheduled = CloneAndValidate(processes);
        int currentTime = 0;
        int completedCount = 0;

        while (completedCount < scheduled.Count)
        {
            SimProcess? current = scheduled
                .Where(process =>
                    process.RemainingTime > 0 &&
                    process.ArrivalTime <= currentTime)
                .OrderBy(process => process.RemainingTime)
                .ThenBy(process => process.ArrivalTime)
                .ThenBy(process => process.Id, StringComparer.Ordinal)
                .FirstOrDefault();

            if (current is null)
            {
                currentTime = NextArrivalTime(scheduled, currentTime);
                continue;
            }

            StartProcess(current, currentTime);
            current.RemainingTime--;
            currentTime++;

            if (current.RemainingTime == 0)
            {
                CompleteProcess(current, currentTime);
                completedCount++;
            }
        }

        return OrderForOutput(scheduled);
    }

    public static List<SimProcess> RunHrrn(IEnumerable<SimProcess> processes)
    {
        List<SimProcess> scheduled = CloneAndValidate(processes);
        int currentTime = 0;
        int completedCount = 0;

        while (completedCount < scheduled.Count)
        {
            SimProcess? next = scheduled
                .Where(process =>
                    process.RemainingTime > 0 &&
                    process.ArrivalTime <= currentTime)
                .OrderByDescending(process =>
                    CalculateResponseRatio(process, currentTime))
                .ThenBy(process => process.ArrivalTime)
                .ThenBy(process => process.Id, StringComparer.Ordinal)
                .FirstOrDefault();

            if (next is null)
            {
                currentTime = NextArrivalTime(scheduled, currentTime);
                continue;
            }

            StartProcess(next, currentTime);
            currentTime += next.BurstTime;
            CompleteProcess(next, currentTime);
            completedCount++;
        }

        return OrderForOutput(scheduled);
    }

    private static double CalculateResponseRatio(
        SimProcess process,
        int currentTime)
    {
        int waitingTime = currentTime - process.ArrivalTime;

        // The cast is essential. Without it, integer division can select
        // the wrong HRRN process.
        return (waitingTime + process.BurstTime) /
               (double)process.BurstTime;
    }

    private static List<SimProcess> CloneAndValidate(
        IEnumerable<SimProcess> processes)
    {
        ArgumentNullException.ThrowIfNull(processes);

        List<SimProcess> clones = processes
            .Select(process =>
                process?.CloneForSimulation() ??
                throw new ArgumentException(
                    "The process collection cannot contain null values.",
                    nameof(processes)))
            .ToList();

        if (clones.Count == 0)
        {
            throw new ArgumentException(
                "The process collection cannot be empty.",
                nameof(processes));
        }

        bool duplicateIds = clones
            .GroupBy(process => process.Id, StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateIds)
        {
            throw new ArgumentException(
                "Each process must have a unique ID.",
                nameof(processes));
        }

        return clones;
    }

    private static int NextArrivalTime(
        IEnumerable<SimProcess> processes,
        int currentTime) =>
        processes
            .Where(process =>
                process.RemainingTime > 0 &&
                process.ArrivalTime > currentTime)
            .Min(process => process.ArrivalTime);

    private static void EnqueueArrivals(
        IReadOnlyList<SimProcess> processes,
        Queue<SimProcess> readyQueue,
        ref int nextProcessIndex,
        int currentTime)
    {
        while (
            nextProcessIndex < processes.Count &&
            processes[nextProcessIndex].ArrivalTime <= currentTime)
        {
            readyQueue.Enqueue(processes[nextProcessIndex]);
            nextProcessIndex++;
        }
    }

    private static void StartProcess(SimProcess process, int currentTime)
    {
        if (process.Started)
        {
            return;
        }

        process.ResponseTime = currentTime - process.ArrivalTime;
        process.Started = true;
    }

    private static void CompleteProcess(SimProcess process, int currentTime)
    {
        process.RemainingTime = 0;
        process.CompletionTime = currentTime;
        process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;
        process.WaitingTime = process.TurnaroundTime - process.BurstTime;
    }

    private static List<SimProcess> OrderForOutput(
        IEnumerable<SimProcess> processes) =>
        processes
            .OrderBy(process => process.ArrivalTime)
            .ThenBy(process => process.Id, StringComparer.Ordinal)
            .ToList();
}