# CPU Scheduling Simulator

## Requirements

- .NET 10 SDK (or the version specified in `CpuScheduler.Console.csproj`)
- Git (optional, for cloning the repository)

## Build Instructions

1. Clone the repository:

```bash
git clone <repository-url>
cd CS-3502-CPU-Sim-Project/CpuScheduler.Console
```

2. Restore project dependencies:

```bash
dotnet restore
```

3. Build the project:

```bash
dotnet build
```

4. Run the simulator:

```bash
dotnet run
```

## Project Structure

- **SchedulingAlgorithms.cs** – Implements FCFS, SJF, Priority, Round Robin, SRTF, and HRRN scheduling algorithms.
- **MetricsCalculator.cs** – Computes average waiting time, turnaround time, response time, CPU utilization, and throughput.
- **WorkloadGenerator.cs** – Generates CPU-bound, I/O-bound, and mixed workloads.
- **AlgorithmRanker.cs** – Ranks scheduling algorithms based on performance metrics.
- **CsvExporter.cs** – Exports simulation results to CSV files.
- **Models/** – Contains the data models used by the simulator.
- **Program.cs** – Entry point that runs all workload simulations.

## Output

Running the simulator generates CSV files containing performance metrics for each workload in the `results` directory.
