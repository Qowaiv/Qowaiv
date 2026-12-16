using BenchmarkDotNet.Configs;
using FluentValidation.Results;
using Qowaiv.Validation.Abstractions;
using Qowaiv.Validation.DataAnnotations;
using Qowaiv.Validation.TestData.Complex;
using Specs.Validation.TestData;
using Specs.Validation.TestData.Small;

namespace Benchmarks;

[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class DataAnnotationsBenchmark
{
    private const int Operations = 10_000;
    internal static readonly IDictionary<string, string[]> Empty = new Dictionary<string, string[]>();

    private readonly OfferteAanvraag Complex = Data.Complex;
    private readonly SmallModel Small = Data.Small(Operations);
    private readonly NotCircularModel NotCircular = Data.NotCircular(Operations);

    private readonly OfferteAanvraagValidator ComplexValidator = new();
    private readonly SmallModelValidator SmallValidator = new();
    private readonly NotCircularModelValidator NotCircularValidator = new();

    [BenchmarkCategory(nameof(Complex))]
    [Benchmark(Description = "Qowaiv", Baseline = true)]
    public Result Qowaiv_Complex() => AnnotatedModelValidator.Validate(Complex);

    [Benchmark(Description = "MiniValidation")]
    [BenchmarkCategory(nameof(Complex))]
    public IDictionary<string, string[]> MiniValidator_Complex()
        => MiniValidation.MiniValidator.TryValidate(Complex, out var errors)
        ? Empty
        : errors;

    [Benchmark(Description = "FluentValidation")]
    [BenchmarkCategory(nameof(Complex))]
    public ValidationResult FluentValidator_Complex()
        => ComplexValidator.Validate(Complex);

    [BenchmarkCategory(nameof(Small))]
    [Benchmark(Description = "Qowaiv", Baseline = true, OperationsPerInvoke = Operations)]
    public Result Qowaiv_Small() => AnnotatedModelValidator.Validate(Small);

    [Benchmark(Description = "MiniValidation", OperationsPerInvoke = Operations)]
    [BenchmarkCategory(nameof(Small))]
    public IDictionary<string, string[]> MiniValidator_Small()
        => MiniValidation.MiniValidator.TryValidate(Small, out var errors)
        ? Empty
        : errors;

    [Benchmark(Description = "FluentValidation", OperationsPerInvoke = Operations)]
    [BenchmarkCategory(nameof(Small))]
    public ValidationResult FluentValidator_Small()
        => SmallValidator.Validate(Small);

    [BenchmarkCategory(nameof(NotCircular))]
    [Benchmark(Description = "Qowaiv", Baseline = true, OperationsPerInvoke = Operations)]
    public Result Qowaiv_NotCircular() => AnnotatedModelValidator.Validate(NotCircular);

    [Benchmark(Description = "MiniValidation", OperationsPerInvoke = Operations)]
    [BenchmarkCategory(nameof(NotCircular))]
    public IDictionary<string, string[]> MiniValidator_NotCircular()
        => MiniValidation.MiniValidator.TryValidate(NotCircular, out var errors)
        ? Empty
        : errors;

    [Benchmark(Description = "FluentValidation", OperationsPerInvoke = Operations)]
    [BenchmarkCategory(nameof(NotCircular))]
    public ValidationResult FluentValidator_NotCircular()
        => NotCircularValidator.Validate(NotCircular);
}
