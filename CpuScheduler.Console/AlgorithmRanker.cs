using CpuSchedulerConsole.Models;

namespace CpuSchedulerConsole;

public static class AlgorithmRanker
{
    /// <summary>
    /// Produces a descriptive ranking that prioritizes average waiting time,
    /// then turnaround time, then response time. It is not a universal measure
    /// of the best scheduler for every system.
    /// </summary>
    public static List<MetricsResult> Rank(
        IEnumerable<MetricsResult> metrics)
    {
        ArgumentNullException.ThrowIfNull(metrics);

        List<MetricsResult> results = metrics.ToList();

        if (results.Count == 0)
        {
            throw new ArgumentException(
                "Metrics collection cannot be empty.",
                nameof(metrics));
        }

        return results
            .OrderBy(result => result.AverageWaitingTime)
            .ThenBy(result => result.AverageTurnaroundTime)
            .ThenBy(result => result.AverageResponseTime)
            .ThenBy(result => result.AlgorithmName, StringComparer.Ordinal)
            .ToList();
    }

    public static void PrintRanking(
        string workloadName,
        IEnumerable<MetricsResult> metrics)
    {
        Console.WriteLine();
        Console.WriteLine(
            $"Ranking by Wait, Turnaround, and Response Time ({workloadName})");
        Console.WriteLine(new string('-', 70));

        List<MetricsResult> ranked = Rank(metrics);

        for (int index = 0; index < ranked.Count; index++)
        {
            MetricsResult result = ranked[index];

            Console.WriteLine(
                $"{index + 1,2}. {result.AlgorithmName,-22}" +
                $" Wait={result.AverageWaitingTime,8:F2}" +
                $" Turn={result.AverageTurnaroundTime,8:F2}" +
                $" Response={result.AverageResponseTime,8:F2}");
        }

        Console.WriteLine(
            "Note: this ranking reflects the stated metric order; workload goals may justify a different choice.");
    }
}
