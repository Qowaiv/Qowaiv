# Qowaiv validation benchmarks

## Allowed Values attribute

| Method                | Mean       | Ratio |
|-----------------------|-----------:|------:|
| AllowedValues         | 321.043 us | 1.000 |
| Allowed&lt;T&gt;      |   2.775 us | 0.009 |


## In Range attribute

| IsValid()                | Mean       | Ratio |
|------------------------- |-----------:|------:|
| `[ComponentModel.Range]` |  40.587 us |  1.00 |
| `[InRange<Amount>]`      |   2.678 us |  0.07 |

## DefinedOnly & DefinedEnumOnly attribute

Based on a set of 1 milion (HTTP Status code) enum values.
| IsValid()           | Mean      | Ratio |
|---------------------|----------:|------:|
| `[DefinedEnumOnly]` | 10.666 ms |  1.00 |
| `[DefinedOnly<T>]`  |  5.061 ms |  0.47 |
| `[NotCached]`       | 47.058 ms |  4.42 |
| `[NotCached<T>]`    | 32.838 ms |  3.08 |

Based on a set of 1 milion flag enum values.

| IsValid()           | Mean      | Ratio |
|---------------------|----------:|------:|
| `[DefinedEnumOnly]` |  7.382 ms |  1.00 |
| `[DefinedOnly<T>]`  |  2.940 ms |  0.40 |

## Data Annotations Validation
`DataAnnotationsBenchmark` compares Qowaiv's `AnnotatedModelValidator` with
MiniValidation and FluentValidation. The results are published on
[qowaiv.org](https://qowaiv.org/benchmarks/DataAnnotations/), with versions,
environment, and reproduction steps. In short: Qowaiv validates 2–8× faster
than MiniValidation and 1.2–4.3× faster than FluentValidation, and allocates
about a quarter of what MiniValidation does on the complex model.

``` bash
cd benchmarks
dotnet run --project Bench.Validation -c Release -- --filter "*DataAnnotationsBenchmark*"
```
