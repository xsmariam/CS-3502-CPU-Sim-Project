namespace CpuSchedulerConsole.Models;

/// <summary>
/// Represents a process control block used by the scheduling simulator.
/// </summary>
public sealed class Process
{
    public string Id { get; }
    public int ArrivalTime { get; }
    public int BurstTime { get; }
    public int Priority { get; }

    public int RemainingTime { get; set; }
    public int CompletionTime { get; set; }
    public int WaitingTime { get; set; }
    public int TurnaroundTime { get; set; }
    public int ResponseTime { get; set; }
    public bool Started { get; set; }

    public Process(string id, int arrivalTime, int burstTime, int priority)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Process ID cannot be blank.", nameof(id));
        }

        if (arrivalTime < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(arrivalTime),
                "Arrival time cannot be negative.");
        }

        if (burstTime <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(burstTime),
                "Burst time must be greater than zero.");
        }

        if (priority <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(priority),
                "Priority must be greater than zero. Lower values represent higher priority.");
        }

        Id = id.Trim();
        ArrivalTime = arrivalTime;
        BurstTime = burstTime;
        Priority = priority;
        RemainingTime = burstTime;
        ResponseTime = -1;
    }

    /// <summary>
    /// Returns a fresh copy containing the original process input values only.
    /// Runtime scheduling fields are reset so each algorithm receives identical input.
    /// </summary>
    public Process CloneForSimulation() =>
        new(Id, ArrivalTime, BurstTime, Priority);
}