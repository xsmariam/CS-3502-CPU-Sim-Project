namespace CpuSchedulerConsole.Models;

public sealed record WorkloadConfiguration(
    string Name,
    string Type,
    string Size,
    IReadOnlyList<Process> Processes);