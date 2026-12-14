using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Jobs;

namespace Bench.Validation;

public static class QowaivBenchmark
{
    public static readonly ManualConfig Config = InitConfig();

    private static ManualConfig InitConfig()
    {
        var config = ManualConfig.CreateMinimumViable();

        config.AddJob(Job.Default.WithRuntime(CoreRuntime.Core10_0));
        config.AddJob(Job.Default.WithRuntime(CoreRuntime.Core11_0));

        config.AddDiagnoser(MemoryDiagnoser.Default);
        config.AddExporter(MarkdownExporter.GitHub);
        config.HideColumns(Column.StdDev, Column.RatioSD, Column.AllocRatio);

        return config;
    }
}
