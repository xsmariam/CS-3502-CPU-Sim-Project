using CpuSchedulerConsole.Models;
using SimProcess = CpuSchedulerConsole.Models.Process;

namespace CpuSchedulerConsole;

public static class MetricsCalculator
{
    public static MetricsResult Calculate(
        string algorithmName,
        IReadOnlyCollection<SimProcess> processes)
    {
        if (string.IsNullOrWhiteSpace(algorithmName))
        {
            throw new ArgumentException(
                "Algorithm name cannot be blank.",
                nameof(algorithmName));
        }

        ArgumentNullException.ThrowIfNull(processes);

        if (processes.Count == 0)
        {
            throw new ArgumentException(
                "The process collection cannot be empty.",
                nameof(processes));
        }

        if (processes.Any(process =>
                process.CompletionTime <= 0 ||
                process.ResponseTime < 0 ||
                process.RemainingTime != 0))
        {
            throw new InvalidOperationException(
                "All processes must be completely scheduled before metrics are calculated.");
        }

        double averageWaitingTime =
            processes.Average(process => process.WaitingTime);

        double averageTurnaroundTime =
            processes.Average(process => process.TurnaroundTime);

        double averageResponseTime =
            processes.Average(process => process.ResponseTime);

        int simulationStart = processes.Min(process => process.ArrivalTime);
        int simulationEnd = processes.Max(process => process.CompletionTime);
        int elapsedTime = simulationEnd - simulationStart;
        int totalCpuBusyTime = processes.Sum(process => process.BurstTime);

        double cpuUtilization = elapsedTime == 0
            ? 0.0
            : totalCpuBusyTime / (double)elapsedTime * 100.0;

        // Guard against accidental invalid output if a future algorithm overlaps jobs.
        cpuUtilization = Math.Clamp(cpuUtilization, 0.0, 100.0);

        double throughput = elapsedTime == 0
            ? 0.0
            : processes.Count / (double)elapsedTime;

        return new MetricsResult(
            algorithmName.Trim(),
            averageWaitingTime,
            averageTurnaroundTime,
            averageResponseTime,
            cpuUtilization,
            throughput);
    }
}