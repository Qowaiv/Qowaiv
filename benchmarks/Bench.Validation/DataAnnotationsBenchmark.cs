using Bench.Validation;
using Bench.Validation.Models.Complex;
using FluentValidation.Results;
using Qowaiv.Validation.Abstractions;
using Qowaiv.Validation.DataAnnotations;
using Qowaiv.Validation.TestData;
using System.ComponentModel;

namespace Benchmarks;

public class DataAnnotationsBenchmark
{
    internal static readonly IDictionary<string, string[]> Empty = new Dictionary<string, string[]>();

    internal readonly OfferteAanvraag Complex = Model.Complex;

    private readonly OfferteAanvraagValidator ComplexValidator = new();

    [Benchmark(Baseline = true)]
    [Category(nameof(Complex))]
    public Result Qowaiv() => AnnotatedModelValidator.Validate(Complex);

    [Benchmark]
    [Category(nameof(Complex))]
    public IDictionary<string, string[]> MiniValidator()
        => MiniValidation.MiniValidator.TryValidate(Complex, out var errors)
        ? Empty
        : errors;

    [Benchmark]
    [Category(nameof(Complex))]
    public ValidationResult FluentValidator_Complex()
        => ComplexValidator.Validate(Complex);


    public class Validate_small
    {
        internal readonly BenchmarkModelValidator FluentValidator = new();
        internal BenchmarkModel Model = new();

        [IterationSetup]
        public void Setup() => Model = BenchmarkModel.New(Count);

        [Params(10, 100, 1000, 10_000)]
        public int Count { get; set; }

        [Benchmark]
        public Result Qowaiv() => AnnotatedModelValidator.Validate(Model);


        [Benchmark]
        public FluentValidation.Results.ValidationResult Fluent() => FluentValidator.Validate(Model);

        [Benchmark(Baseline = true)]
        public IDictionary<string, string[]> MiniValidator()
            => MiniValidation.MiniValidator.TryValidate(Model, out var errors)
            ? Empty
            : errors;
    }

    /// <summary>
    /// The model can not contain a circular structure, so the validated
    /// instances do not have to be tracked.
    /// </summary>
    public class Validate_not_circular
    {
        internal readonly NotCircularBenchmarkModelValidator FluentValidator = new();
        internal NotCircularBenchmarkModel Model = new();

        [IterationSetup]
        public void Setup() => Model = NotCircularBenchmarkModel.New(Count);

        [Params(10, 100, 1000, 10_000)]
        public int Count { get; set; }

        [Benchmark]
        public Result Qowaiv() => AnnotatedModelValidator.Validate(Model);

        [Benchmark]
        public FluentValidation.Results.ValidationResult Fluent() => FluentValidator.Validate(Model);

        [Benchmark(Baseline = true)]
        public IDictionary<string, string[]> MiniValidator()
            => MiniValidation.MiniValidator.TryValidate(Model, out var errors)
            ? Empty
            : errors;
    }
}
