# Benchmarks

In these benchmarks, Qowaiv parses IBANs 3–6× faster than IbanNet, and validates
models 2–8× faster than MiniValidation and 1.2–4.3× faster than FluentValidation.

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
with Qowaiv's `InternationalBankAccountNumber` (package
[`Qowaiv`](https://www.nuget.org/packages/Qowaiv)) and
[IbanNet](https://github.com/skwasjer/IbanNet), with a regex parser as reference.

- Qowaiv parses IBANs 3–6× faster than IbanNet. For machine-readable input it
  allocates 3 B per IBAN, against 161 B for IbanNet.
- Qowaiv reads IBANs from JSON more than 3× faster than IbanNet. Writing them
  to JSON is about equally fast.
- Choose Qowaiv for IBAN parsing, unless you need IbanNet's extra
  functionality, such as the bank and branch identifiers from its registry.

See [the full results, including BenchmarkDotNet environment headers and
reproduction notes](Iban.md).

## Qowaiv.Validation.DataAnnotations vs MiniValidation vs FluentValidation

This benchmark compares validating the same model fixtures with Qowaiv's
[`AnnotatedModelValidator`](../validation/data-annotation/README.md) (package
[`Qowaiv.Validation.DataAnnotations`](https://www.nuget.org/packages/Qowaiv.Validation.DataAnnotations)),
[MiniValidation](https://github.com/DamianEdwards/MiniValidation), and
[FluentValidation](https://fluentvalidation.net).

- Qowaiv validates 2–8× faster than MiniValidation, and 1.2–4.3× faster than
  FluentValidation.
- On a model of more than 50 entities, Qowaiv allocates about 15.6 KB per
  validation, against 60 KB for MiniValidation and 188 KB for FluentValidation.
- For repeated validation of attribute-annotated models, Qowaiv is the fastest
  option measured here.
- FluentValidation remains the better fit for cross-property constraints or
  validators that live outside the model.

See [the full results, including BenchmarkDotNet environment headers and
reproduction notes](DataAnnotations.md).

The same benchmark projects also contain measurements for other Qowaiv types,
including amount JSON serialization, decimal rounding, email parsing,
percentage operations, UUID parsing/formatting, and `System.Text.Json`
serialization. Those results are in [`benchmarks/Bench/README.md`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench/README.md)
and [`benchmarks/Bench.Validation/README.md`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench.Validation/README.md).
