# Qowaiv.Validation.DataAnnotations vs MiniValidation vs FluentValidation performance benchmark

In these benchmarks, Qowaiv.Validation.DataAnnotations validates models 2–8×
faster than MiniValidation and 1.2–4.3× faster than FluentValidation.

This benchmark compares the `AnnotatedModelValidator` of the
[`Qowaiv.Validation.DataAnnotations`](https://www.nuget.org/packages/Qowaiv.Validation.DataAnnotations)
package with [MiniValidation](https://github.com/DamianEdwards/MiniValidation)
and [FluentValidation](https://fluentvalidation.net).

Microsoft's [data annotations](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations)
allow decorating models to define their constraints/invariants. Although using
[SVOs](../svo/README.md) can reduce the need for data annotations dramatically,
annotations still have their role.

## Recommendation

For repeated validation of attribute-annotated models, Qowaiv is the fastest
option measured here. Compared with MiniValidation:

- The complex model is validated about **2.0× faster** on .NET 10 and **2.3× faster** on .NET 11.
- The small model is validated about **3.2× faster** on .NET 10 and **3.0× faster** on .NET 11.
- The non-circular model is validated about **7.6× faster** on .NET 10 and **8.2× faster** on .NET 11.
- On the complex model, Qowaiv allocates about **15.6 KB** per validation
  versus **60.2 KB** for MiniValidation and **188 KB** for FluentValidation.

Choose [FluentValidation](https://fluentvalidation.net) when constraints involve
different parts of the model, or when validators should live outside the model.
It is not replaced by these results. MiniValidation can still be a reasonable
choice in dependency-sensitive applications where validation throughput is not
a bottleneck. These are microbenchmarks, not a full feature comparison.

## Usage

``` bash
dotnet add package Qowaiv.Validation.DataAnnotations
```

```csharp
using Qowaiv.Validation.Abstractions;
using Qowaiv.Validation.DataAnnotations;

Result<Order> result = AnnotatedModelValidator.Validate(order);

if (!result.IsValid)
{
    foreach (var message in result.Messages)
    {
        Console.WriteLine($"{message.PropertyName}: {message.Message}");
    }
}
```

The validator also validates nested models and the items of collections. See
[Qowaiv DataAnnotations based validation](../validation/data-annotation/README.md)
for the attributes and options.

## Published run

| Item | Version / value |
|------|-----------------|
| Qowaiv | 11.2.1 |
| MiniValidation | 0.10.0 |
| FluentValidation | 12.2.0 |
| BenchmarkDotNet | 0.16.0-preview.2 |
| Runtimes | .NET 10.0.15 and .NET 11.0.0 |
| Published | 2026-12-16 |
| Source | [`DataAnnotationsBenchmark.cs`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench.Validation/DataAnnotationsBenchmark.cs),<br>[`Model.cs`](https://github.com/Qowaiv/Qowaiv/blob/main/src/Specs.Validation.TestData/Model.cs),<br>[`Complex/`](https://github.com/Qowaiv/Qowaiv/tree/main/src/Specs.Validation.TestData/Complex) |

Versions reflect the repository at the publication date. Re-run the benchmarks
when dependencies change before quoting these numbers as current.

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
12th Gen Intel Core i7-12700H 2.69GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  Job-GVKUBM : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-IHFIKV : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
```

## Workload

- `Complex`: one `OfferteAanvraag` graph with more than 50 entities, most with
  at least one `[Validation]` attribute. One invocation validates the whole
  graph.
- `Small` and `NotCircular`: a root model with 10,000 children. BenchmarkDotNet's
  `OperationsPerInvoke` is 10,000, so the timings and allocations are per child.
- All three validators receive the same pre-built model instances. Model and validator construction is outside the timed methods.
- Qowaiv uses `AnnotatedModelValidator.Validate`, MiniValidation uses `MiniValidator.TryValidate`, and FluentValidation uses pre-built `AbstractValidator<T>` instances. The rule definitions are linked above for review.

## Why .NET's built-in `Validator` is not included

`System.ComponentModel.DataAnnotations.Validator` (`Validator.TryValidateObject`)
only validates the properties of the object it is given. It does not validate
nested models or the items of collections, so it can not validate the object
graphs used in this benchmark. Qowaiv, MiniValidation, and FluentValidation can.

## How to read the results

Lower is better. `Error` is BenchmarkDotNet's standard error, and `Allocated` is bytes per operation. The `Ratio` column uses Qowaiv as the baseline; a ratio above 1.00 means slower than Qowaiv. For `Small` and `NotCircular`, an operation is one of the 10,000 children.

## Results

| Method           | Runtime   | Categories  | Mean         | Error       | Median       | Ratio | Gen0    | Gen1   | Gen2   | Allocated |
|------------------|-----------|-------------|-------------:|------------:|-------------:|------:|--------:|-------:|-------:|----------:|
| Qowaiv           | .NET 10.0 | Complex     |  33,583.6 ns | 2,163.16 ns |  34,208.8 ns |  1.00 |  1.2207 |      - |      - |   15640 B |
| MiniValidation   | .NET 10.0 | Complex     |  66,567.4 ns |   882.92 ns |  66,504.2 ns |  2.04 |  4.7607 |      - |      - |   60246 B |
| FluentValidation | .NET 10.0 | Complex     | 120,138.4 ns | 2,357.25 ns | 119,429.1 ns |  3.69 | 14.8926 |      - |      - |  187988 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 11.0 | Complex     |  29,180.4 ns |   549.67 ns |  28,955.8 ns |  1.00 |  1.2207 |      - |      - |   15640 B |
| MiniValidation   | .NET 11.0 | Complex     |  67,322.1 ns | 1,324.20 ns |  67,014.4 ns |  2.31 |  4.7607 |      - |      - |   60246 B |
| FluentValidation | .NET 11.0 | Complex     | 124,679.9 ns | 2,460.29 ns | 124,824.6 ns |  4.28 | 14.8926 | 0.1221 |      - |  187915 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 10.0 | NotCircular |     177.8 ns |     3.52 ns |     177.0 ns |  1.00 |  0.0285 |      - |      - |     360 B |
| MiniValidation   | .NET 10.0 | NotCircular |   1,339.9 ns |    10.87 ns |   1,342.5 ns |  7.55 |  0.1391 | 0.0422 | 0.0281 |    1571 B |
| FluentValidation | .NET 10.0 | NotCircular |     361.7 ns |     7.20 ns |     358.5 ns |  2.04 |  0.0781 | 0.0004 |      - |     981 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 11.0 | NotCircular |     160.9 ns |     3.06 ns |     160.0 ns |  1.00 |  0.0285 |      - |      - |     360 B |
| MiniValidation   | .NET 11.0 | NotCircular |   1,309.4 ns |    26.07 ns |   1,315.5 ns |  8.15 |  0.1391 | 0.0422 | 0.0281 |    1571 B |
| FluentValidation | .NET 11.0 | NotCircular |     507.4 ns |     6.75 ns |     508.3 ns |  3.16 |  0.0781 | 0.0004 |      - |     981 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 10.0 | Small       |     563.6 ns |    11.16 ns |     564.4 ns |  1.00 |  0.0531 | 0.0258 | 0.0195 |     540 B |
| MiniValidation   | .NET 10.0 | Small       |   1,817.4 ns |    61.71 ns |   1,744.6 ns |  3.23 |  0.1516 | 0.0484 | 0.0281 |    1740 B |
| FluentValidation | .NET 10.0 | Small       |     931.3 ns |    17.30 ns |     931.7 ns |  1.65 |  0.1500 |      - |      - |    1884 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 11.0 | Small       |     594.3 ns |    12.37 ns |     591.3 ns |  1.00 |  0.0535 | 0.0250 | 0.0199 |     540 B |
| MiniValidation   | .NET 11.0 | Small       |   1,792.6 ns |    35.35 ns |   1,796.5 ns |  3.03 |  0.1500 | 0.0438 | 0.0281 |    1740 B |
| FluentValidation | .NET 11.0 | Small       |     687.3 ns |    12.74 ns |     681.6 ns |  1.16 |  0.1500 |      - |      - |    1884 B |

## Choosing a validator

| Scenario | Recommendation | Reason |
|----------|----------------|--------|
| Attribute-annotated models are validated repeatedly | Qowaiv | Fastest option and lowest allocations in these runs. |
| Nested or potentially circular object graphs | Qowaiv | The complex benchmark exercises a 50+ entity graph; circular tracking is optimized. |
| Cross-property constraints or validators outside the model | FluentValidation | Its rule-based model is designed for that separation. |
| Minimal dependencies matter more than throughput | MiniValidation | Lightweight attribute-based validation can be sufficient. |
| Validation is not on a hot path | Any | Choose on API fit and maintainability rather than these numbers. |

## What this benchmark does not measure

- Validation failures with many generated messages.
- Custom attributes that require a fresh `ValidationContext` or service provider.
- First-call/JIT cost; validators and models are prepared before the timed methods.
- Arbitrary model shapes, dependency-injection setups, or end-to-end application throughput.
- Feature parity between data annotations and FluentValidation rules. The model sources are linked for review.

## Why Qowaiv is fast here

- Annotations are resolved once per type and cached, not per validation or per property.
- Member getters are precompiled, so no per-property reflection happens while validating.
- A single `ValidationContext` is reused when the attributes do not need one.
- The circular-reference tracker is only created for models that can be circular.
- Attributes work directly on `object` values, avoiding generic dispatch and LINQ on the hot path.
- Member paths are not allocated as separate strings unless a validation message is generated. This saves a lot of string allocations.

## Reproduce

Run from `benchmarks/` so `Directory.Build.rsp` disables analyzers. Add `-j Dry` to smoke-test the setup before taking a full measurement. Reports are written to `BenchmarkDotNet.Artifacts/results/` relative to the launch directory.

``` bash
cd benchmarks
dotnet run --project Bench.Validation -c Release -- --filter "*DataAnnotationsBenchmark*"
```
