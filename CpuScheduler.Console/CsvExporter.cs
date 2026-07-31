using System.Globalization;
using System.Text;
using CpuSchedulerConsole.Models;

namespace CpuSchedulerConsole;

public static class CsvExporter
{
    private const string Header =
        "Workload,Type,Size,Algorithm,AverageWaitingTime," +
        "AverageTurnaroundTime,AverageResponseTime,CpuUtilization,Throughput";

    public static void ExportMetrics(
        string filePath,
        string workloadName,
        string workloadType,
        string workloadSize,
        IReadOnlyCollection<MetricsResult> metrics)
    {
        ValidateArguments(filePath, metrics);
        CreateOutputDirectory(filePath);

        using var writer = new StreamWriter(
            filePath,
            append: false,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        writer.WriteLine(Header);
        WriteRows(writer, workloadName, workloadType, workloadSize, metrics);
    }

    public static void AppendCombinedMetrics(
        string filePath,
        string workloadName,
        string workloadType,
        string workloadSize,
        IReadOnlyCollection<MetricsResult> metrics,
        bool includeHeader)
    {
        ValidateArguments(filePath, metrics);
        CreateOutputDirectory(filePath);

        using var writer = new StreamWriter(
            filePath,
            append: !includeHeader,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        if (includeHeader)
        {
            writer.WriteLine(Header);
        }

        WriteRows(writer, workloadName, workloadType, workloadSize, metrics);
    }

    private static void WriteRows(
        TextWriter writer,
        string workloadName,
        string workloadType,
        string workloadSize,
        IEnumerable<MetricsResult> metrics)
    {
        foreach (MetricsResult result in metrics)
        {
            writer.WriteLine(string.Join(",",
                Escape(workloadName),
                Escape(workloadType),
                Escape(workloadSize),
                Escape(result.AlgorithmName),
                Format(result.AverageWaitingTime, "F2"),
                Format(result.AverageTurnaroundTime, "F2"),
                Format(result.AverageResponseTime, "F2"),
                Format(result.CpuUtilization, "F2"),
                Format(result.Throughput, "F4")));
        }
    }

    private static string Format(double value, string format) =>
        value.ToString(format, CultureInfo.InvariantCulture);

    private static string Escape(string? value)
    {
        value ??= string.Empty;

        if (value.IndexOfAny([',', '"', '\n', '\r']) >= 0)
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }

    private static void ValidateArguments(
        string filePath,
        IReadOnlyCollection<MetricsResult> metrics)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(
                "Output file path cannot be blank.",
                nameof(filePath));
        }

        ArgumentNullException.ThrowIfNull(metrics);

        if (metrics.Count == 0)
        {
            throw new ArgumentException(
                "Metrics collection cannot be empty.",
                nameof(metrics));
        }
    }

    private static void CreateOutputDirectory(string filePath)
    {
        string? directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
