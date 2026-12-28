using BenchmarkDotNet.Running;

namespace Bench.Validation;

internal static class Program
{
    public static void Main(string[] args) => BenchmarkSwitcher
        .FromAssembly(typeof(QowaivBenchmark).Assembly)
        .Run(args, QowaivBenchmark.Config);
}
