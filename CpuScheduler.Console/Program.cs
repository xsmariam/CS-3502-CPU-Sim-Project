using CpuSchedulerConsole;
using CpuSchedulerConsole.Models;
using SimProcess = CpuSchedulerConsole.Models.Process;

const int roundRobinQuantum = 3;

try
{
    ValidationTests.RunAll();

    List<WorkloadConfiguration> workloads = CreateWorkloads();

    string outputDirectory = Path.Combine(
        Directory.GetCurrentDirectory(),
        "results");

    Directory.CreateDirectory(outputDirectory);

    string combinedOutputFilePath = Path.Combine(
        outputDirectory,
        "all_workload_metrics.csv");

    bool includeCombinedHeader = true;

    Console.WriteLine("CPU Scheduling Simulator");
    Console.WriteLine("========================");
    Console.WriteLine($"Round Robin quantum: {roundRobinQuantum}");
    Console.WriteLine();

    foreach (WorkloadConfiguration workload in workloads)
    {
        Console.WriteLine($"Running workload: {workload.Name}");
        Console.WriteLine($"Type: {workload.Type}");
        Console.WriteLine($"Size: {workload.Size}");
        Console.WriteLine($"Process count: {workload.Processes.Count}");

        List<MetricsResult> metrics = RunAllAlgorithms(
            workload.Processes,
            roundRobinQuantum);

        PrintMetricsSummary(workload.Name, metrics);
        AlgorithmRanker.PrintRanking(workload.Name, metrics);

        string individualOutputFilePath = Path.Combine(
            outputDirectory,
            $"{workload.Name}_metrics.csv");

        CsvExporter.ExportMetrics(
            individualOutputFilePath,
            workload.Name,
            workload.Type,
            workload.Size,
            metrics);

        CsvExporter.AppendCombinedMetrics(
            combinedOutputFilePath,
            workload.Name,
            workload.Type,
            workload.Size,
            metrics,
            includeCombinedHeader);

        includeCombinedHeader = false;

        Console.WriteLine($"CSV exported to: {individualOutputFilePath}");
        Console.WriteLine(new string('-', 82));
    }

    Console.WriteLine();
    Console.WriteLine("Simulation complete.");
    Console.WriteLine($"Results folder: {outputDirectory}");
    Console.WriteLine($"Combined CSV: {combinedOutputFilePath}");
}
catch (Exception exception)
{
    Console.Error.WriteLine("The simulator stopped because of an error:");
    Console.Error.WriteLine(exception.Message);
    Environment.ExitCode = 1;
}

static List<WorkloadConfiguration> CreateWorkloads() =>
[
    new(
        "small_cpu_bound",
        "CPU Bound",
        "Small",
        WorkloadGenerator.GenerateCpuBound(8, seed: 101)),

    new(
        "small_io_bound",
        "I/O Bound (approximated by short CPU bursts)",
        "Small",
        WorkloadGenerator.GenerateIoBound(8, seed: 102)),

    new(
        "small_mixed",
        "Mixed",
        "Small",
        WorkloadGenerator.GenerateMixed(8, seed: 103)),

    new(
        "medium_cpu_bound",
        "CPU Bound",
        "Medium",
        WorkloadGenerator.GenerateCpuBound(30, seed: 201)),

    new(
        "medium_io_bound",
        "I/O Bound (approximated by short CPU bursts)",
        "Medium",
        WorkloadGenerator.GenerateIoBound(30, seed: 202)),

    new(
        "medium_mixed",
        "Mixed",
        "Medium",
        WorkloadGenerator.GenerateMixed(30, seed: 203)),

    new(
        "large_cpu_bound",
        "CPU Bound",
        "Large",
        WorkloadGenerator.GenerateCpuBound(120, seed: 301)),

    new(
        "large_io_bound",
        "I/O Bound (approximated by short CPU bursts)",
        "Large",
        WorkloadGenerator.GenerateIoBound(120, seed: 302)),

    new(
        "large_mixed",
        "Mixed",
        "Large",
        WorkloadGenerator.GenerateMixed(120, seed: 303))
];

static List<MetricsResult> RunAllAlgorithms(
    IReadOnlyList<SimProcess> workload,
    int roundRobinQuantum)
{
    var metrics = new List<MetricsResult>();

    AddMetrics("FCFS", SchedulingAlgorithms.RunFcfs(workload));
    AddMetrics("SJF", SchedulingAlgorithms.RunSjf(workload));
    AddMetrics("Priority", SchedulingAlgorithms.RunPriority(workload));
    AddMetrics(
        $"Round Robin (Q={roundRobinQuantum})",
        SchedulingAlgorithms.RunRoundRobin(workload, roundRobinQuantum));
    AddMetrics("SRTF", SchedulingAlgorithms.RunSrtf(workload));
    AddMetrics("HRRN", SchedulingAlgorithms.RunHrrn(workload));

    return metrics;

    void AddMetrics(string algorithmName, List<SimProcess> result)
    {
        metrics.Add(MetricsCalculator.Calculate(algorithmName, result));
    }
}

static void PrintMetricsSummary(
    string workloadName,
    IEnumerable<MetricsResult> metrics)
{
    Console.WriteLine();
    Console.WriteLine($"Metrics for {workloadName}");
    Console.WriteLine(
        $"{"Algorithm",-22}" +
        $"{"Avg Wait",12}" +
        $"{"Avg Turn",12}" +
        $"{"Avg Resp",12}" +
        $"{"CPU %",10}" +
        $"{"Throughput",13}");
    Console.WriteLine(new string('-', 81));

    foreach (MetricsResult result in metrics)
    {
        Console.WriteLine(
            $"{result.AlgorithmName,-22}" +
            $"{result.AverageWaitingTime,12:F2}" +
            $"{result.AverageTurnaroundTime,12:F2}" +
            $"{result.AverageResponseTime,12:F2}" +
            $"{result.CpuUtilization,10:F2}" +
            $"{result.Throughput,13:F4}");
    }

    Console.WriteLine();
}