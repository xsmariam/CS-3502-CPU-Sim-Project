using CpuSchedulerConsole.Models;
using SimProcess = CpuSchedulerConsole.Models.Process;

namespace CpuSchedulerConsole;

/// <summary>
/// Lightweight deterministic checks that require no external test framework.
/// They provide hand-verifiable evidence that the core calculations are correct.
/// </summary>
public static class ValidationTests
{
    public static void RunAll()
    {
        Console.WriteLine("Running deterministic validation checks...");

        ValidateFcfsHandCalculation();
        ValidateSrtfHandCalculation();
        ValidateRoundRobinHandCalculation();
        ValidateHrrnUsesFractionalRatios();
        ValidateIdleCpuMetrics();
        ValidateAllAlgorithmsPreserveInvariants();

        Console.WriteLine("All validation checks passed.");
        Console.WriteLine();
    }

    private static void ValidateFcfsHandCalculation()
    {
        List<SimProcess> result = SchedulingAlgorithms.RunFcfs(
            WorkloadGenerator.CreateHandVerifiedWorkload());

        AssertProcess(result, "P1", completion: 8, waiting: 0, turnaround: 8, response: 0);
        AssertProcess(result, "P2", completion: 12, waiting: 7, turnaround: 11, response: 7);
        AssertProcess(result, "P3", completion: 21, waiting: 10, turnaround: 19, response: 10);
        AssertProcess(result, "P4", completion: 26, waiting: 18, turnaround: 23, response: 18);
    }

    private static void ValidateSrtfHandCalculation()
    {
        List<SimProcess> workload =
        [
            new("P1", 0, 8, 1),
            new("P2", 1, 4, 1),
            new("P3", 2, 2, 1)
        ];

        List<SimProcess> result = SchedulingAlgorithms.RunSrtf(workload);

        AssertProcess(result, "P1", completion: 14, waiting: 6, turnaround: 14, response: 0);
        AssertProcess(result, "P2", completion: 7, waiting: 2, turnaround: 6, response: 0);
        AssertProcess(result, "P3", completion: 4, waiting: 0, turnaround: 2, response: 0);
    }

    private static void ValidateRoundRobinHandCalculation()
    {
        List<SimProcess> workload =
        [
            new("P1", 0, 5, 1),
            new("P2", 1, 3, 1)
        ];

        List<SimProcess> result = SchedulingAlgorithms.RunRoundRobin(workload, 2);

        AssertProcess(result, "P1", completion: 8, waiting: 3, turnaround: 8, response: 0);
        AssertProcess(result, "P2", completion: 7, waiting: 3, turnaround: 6, response: 1);
    }

    private static void ValidateHrrnUsesFractionalRatios()
    {
        // At time 4, P2 ratio is 1.75 and P3 ratio is 1.50.
        // Integer division would tie them at 1 and incorrectly choose P3 by arrival time.
        List<SimProcess> workload =
        [
            new("P1", 0, 4, 1),
            new("P3", 1, 6, 1),
            new("P2", 1, 4, 1)
        ];

        List<SimProcess> result = SchedulingAlgorithms.RunHrrn(workload);

        AssertProcess(result, "P2", completion: 8, waiting: 3, turnaround: 7, response: 3);
        AssertProcess(result, "P3", completion: 14, waiting: 7, turnaround: 13, response: 7);
    }

    private static void ValidateIdleCpuMetrics()
    {
        List<SimProcess> workload =
        [
            new("P1", 2, 2, 1),
            new("P2", 7, 1, 1)
        ];

        List<SimProcess> result = SchedulingAlgorithms.RunFcfs(workload);
        MetricsResult metrics = MetricsCalculator.Calculate("FCFS", result);

        AssertApproximately(50.0, metrics.CpuUtilization, "Idle CPU utilization");
        AssertApproximately(2.0 / 6.0, metrics.Throughput, "Idle CPU throughput");
    }

    private static void ValidateAllAlgorithmsPreserveInvariants()
    {
        List<SimProcess> workload = WorkloadGenerator.GenerateMixed(20, seed: 9001);

        var results = new List<List<SimProcess>>
        {
            SchedulingAlgorithms.RunFcfs(workload),
            SchedulingAlgorithms.RunSjf(workload),
            SchedulingAlgorithms.RunPriority(workload),
            SchedulingAlgorithms.RunRoundRobin(workload, 3),
            SchedulingAlgorithms.RunSrtf(workload),
            SchedulingAlgorithms.RunHrrn(workload)
        };

        foreach (List<SimProcess> algorithmResult in results)
        {
            foreach (SimProcess process in algorithmResult)
            {
                AssertEqual(
                    process.CompletionTime - process.ArrivalTime,
                    process.TurnaroundTime,
                    $"{process.Id} turnaround invariant");

                AssertEqual(
                    process.TurnaroundTime - process.BurstTime,
                    process.WaitingTime,
                    $"{process.Id} waiting invariant");

                if (process.WaitingTime < 0 || process.ResponseTime < 0)
                {
                    throw new InvalidOperationException(
                        $"Validation failed: {process.Id} has a negative timing metric.");
                }
            }
        }
    }

    private static void AssertProcess(
        IEnumerable<SimProcess> processes,
        string id,
        int completion,
        int waiting,
        int turnaround,
        int response)
    {
        SimProcess process = processes.Single(item => item.Id == id);

        AssertEqual(completion, process.CompletionTime, $"{id} completion");
        AssertEqual(waiting, process.WaitingTime, $"{id} waiting");
        AssertEqual(turnaround, process.TurnaroundTime, $"{id} turnaround");
        AssertEqual(response, process.ResponseTime, $"{id} response");
    }

    private static void AssertEqual(int expected, int actual, string label)
    {
        if (expected != actual)
        {
            throw new InvalidOperationException(
                $"Validation failed for {label}. Expected {expected}, actual {actual}.");
        }
    }

    private static void AssertApproximately(
        double expected,
        double actual,
        string label,
        double tolerance = 0.000001)
    {
        if (Math.Abs(expected - actual) > tolerance)
        {
            throw new InvalidOperationException(
                $"Validation failed for {label}. Expected {expected}, actual {actual}.");
        }
    }
}