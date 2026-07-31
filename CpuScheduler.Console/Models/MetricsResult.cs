namespace CpuSchedulerConsole.Models;

public sealed record MetricsResult(
    string AlgorithmName,
    double AverageWaitingTime,
    double AverageTurnaroundTime,
    double AverageResponseTime,
    double CpuUtilization,
    double Throughput);