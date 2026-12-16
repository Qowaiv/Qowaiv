# Benchmarks

Qowaiv publishes [BenchmarkDotNet](https://benchmarkdotnet.org/) benchmarks to
make performance characteristics transparent and comparable. The benchmark
source lives in [`benchmarks/Bench`](https://github.com/Qowaiv/Qowaiv/tree/main/benchmarks/Bench)
and [`benchmarks/Bench.Validation`](https://github.com/Qowaiv/Qowaiv/tree/main/benchmarks/Bench.Validation),
and can be run locally.

Run from `benchmarks/` so `Directory.Build.rsp` disables analyzers for both the
benchmark project and BenchmarkDotNet's generated projects:

``` bash
cd benchmarks
dotnet run --project Bench -c Release -- --filter "*"
```

Reports are written to `BenchmarkDotNet.Artifacts/results/` relative to the
launch directory. The published pages below are the canonical source for
versions, environment, interpretation, and reproduction steps.

## Qowaiv IBAN vs IbanNet (IBAN.NET)

This benchmark compares parsing and `System.Text.Json` (de)serialization of an
[International Bank Account Number (IBAN)](../svo/InternationalBankAccountNumber.md)
with Qowaiv and [IbanNet](https://github.com/skwasjer/IbanNet), with a regex
parser as reference.

- Choose Qowaiv when IBAN when the extra functionality of IBAN.NET (access to
  bank identifier, or branch), otherwise IBAN.NET.

See [the full results, including BenchmarkDotNet environment headers and
reproduction notes](Iban.md).

## Qowaiv DataAnnotations validation vs MiniValidation vs FluentValidation

This benchmark compares validating the same model fixtures with Qowaiv's
[AnnotatedModelValidator](../validation/data-annotation/README.md),
[MiniValidation](https://github.com/DamianEdwards/MiniValidation), and
[FluentValidation](https://fluentvalidation.net).

- For repeated validation of attribute-annotated models, Qowaiv is the fastest
  option measured here.
- FluentValidation remains the better fit for cross-property constraints or
  validators that live outside the model.

See [the full results, including BenchmarkDotNet environment headers and
reproduction notes](DataAnnotations.md).

The same benchmark projects also contain measurements for other Qowaiv types,
including amount JSON serialization, decimal rounding, email parsing,
percentage operations, UUID parsing/formatting, and `System.Text.Json`
serialization. See [`benchmarks/Bench/README.md`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench/README.md)
and [`benchmarks/Bench.Validation/README.md`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench.Validation/README.md)
for the full set of results.
