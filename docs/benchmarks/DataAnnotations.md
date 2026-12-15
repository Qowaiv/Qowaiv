# Qowaiv Data Anntations Validation v.s. MiniValidator

Microsoft's [data annotations](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations)
allow for decoration models to define there constraints/invariants. Although
using [SVOs](../svo/README.md) can reduce the need to use data annotations
dramatically, it still has its role.

Microsoft's own implementation is limited (it does not support nesting) and
considered slow, and the [MiniValidator](https://github.com/DamianEdwards/MiniValidation)
is considered a beter and fast alternative. However, this benchmarks show that
`Qowaiv.Validation.DataAnnotations.DataAnnontationsValidator` is way faster.

## Results

The table below compares validating a complex model with more than 50 different
entities, which have multiple properties of which most are annotated with at
east one `[Validation]` attribute.

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
12th Gen Intel Core i7-12700H 2.69GHz, 1 CPU, 20 logical and 14 physical cores
Memory: 31,68 GB Total, 3,18 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  Job-GVKUBM : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-IHFIKV : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3

```

| Method        | Runtime   | Mean     | Error    | Ratio | Gen0   | Gen1   | Allocated | 
|-------------- |---------- |---------:|---------:|------:|-------:|-------:|----------:|
| Qowaiv        | .NET 10.0 | 24.75 μs | 0.488 μs |  1.00 | 1.2207 |      - |  15.27 KB | 
| MiniValidator | .NET 10.0 | 71.72 μs | 1.428 μs |  2.90 | 4.7607 |      - |  58.83 KB | 
|               |           |          |          |       |        |        |           | 
| Qowaiv        | .NET 11.0 | 20.01 μs | 0.228 μs |  1.00 | 1.2207 |      - |  15.27 KB | 
| MiniValidator | .NET 11.0 | 69.05 μs | 1.572 μs |  3.45 | 4.7607 |      - |  58.83 KB | 
