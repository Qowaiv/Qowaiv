# Benchmarks

Qowaiv publishes [BenchmarkDotNet](https://benchmarkdotnet.org/) benchmarks to
make performance characteristics transparent and comparable. The benchmark
source lives in [`benchmarks/Bench`](https://github.com/Qowaiv/Qowaiv/tree/main/benchmarks/Bench)
and can be run locally.

``` bash
cd benchmarks
dotnet run --project Bench -c Release -- --filter "*"
```

## Qowaiv IBAN vs IBAN.NET

This benchmark compares parsing (and JSON (de)serializing) an
[International Bank Account Number (IBAN)](../svo/InternationalBankAccountNumber.md)
with Qowaiv and [IBAN.NET](https://github.com/skwasjer/IbanNet).
JSON deserialization and serialization.

See [the full results, including BenchmarkDotNet environment headers and
reproduction notes](Iban.md).

# Qowaiv Data Annotations Validation vs. MiniValidation vs. FluentValidation

This benchmark compares validating models using Qowaiv's [AnnotatedModelValidator](../validation/data-annotation/README.md),
[MiniValidation](https://github.com/DamianEdwards/MiniValidation), and
[FluentValidation](https://fluentvalidation.net).

See [the full results, including BenchmarkDotNet environment headers and
reproduction notes](DataAnnotations.md).

The same benchmark project also contains measurements for other Qowaiv types,
including amount JSON serialization, decimal rounding, email parsing,
percentage operations, UUID parsing/formatting, and `System.Text.Json`
serialization. See
[`benchmarks/Bench/README.md`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench/README.md)
for the full set of results.

