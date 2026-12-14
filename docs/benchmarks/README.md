# Benchmarks

Qowaiv publishes [BenchmarkDotNet](https://benchmarkdotnet.org/) benchmarks to
make performance characteristics transparent and comparable. The benchmark
source lives in [`benchmarks/Bench`](https://github.com/Qowaiv/Qowaiv/tree/main/benchmarks/Bench)
and can be run locally.

``` bash
cd benchmarks
dotnet run --project Bench -c Release -- --filter "*"
```

Run from `benchmarks/` so the local `Directory.Build.rsp` applies; it disables
analyzers for both the benchmark project and the projects BenchmarkDotNet
generates. Use `--filter` to run a specific benchmark, for example
`--filter "*Iban*"`.

## Qowaiv IBAN vs IBAN.NET performance benchmark

This benchmark compares parsing an
[International Bank Account Number (IBAN)](../svo/InternationalBankAccountNumber.md)
with Qowaiv, [IBAN.NET](https://github.com/skwasjer/IbanNet), and a reference
regex-based parser. It covers machine-readable input (no spaces) and
human-readable input (formatted with spaces).

Why Qowaiv is fast:

- A specialized parser instead of a regular expression.
- Read-only spans to avoid intermediate allocations.
- BBAN structure lookups per country.
- Machine-readable input is handled as the fast path.
- The `mod 97` checksum is reduced to the minimum required work.

| Parsing  | Input   | Mean      | Ratio | Gen0    | Gen1   | Allocated | Alloc Ratio |
|----------|---------|----------:|------:|--------:|-------:|----------:|------------:|
| Qowaiv   | machine |  32.23 ns |  1.00 |       - |      - |    0.3 kB |        1.00 |
| Iban.NET | machine | 220.85 ns |  6.85 | 12.4512 | 3.9063 |  159.0 kB |      473.31 |
| Regex    | machine | 239.50 ns |  7.43 | 23.4375 | 4.6387 |  294.0 kB |      875.19 |
|          |         |           |       |         |        |           |             |
| Qowaiv   | human   |  81.42 ns |  1.00 |  5.7373 | 1.0986 |   72.6 kB |        1.00 |
| Iban.NET | human   | 216.51 ns |  2.66 | 12.4512 | 3.9063 |  159.0 kB |        2.19 |
| Regex    | human   | 238.68 ns |  2.94 | 24.1699 | 4.6387 |  305.1 kB |        4.20 |

Notes:

- Mean is the time per IBAN parse (`OperationsPerInvoke` is used in the
  benchmark).
- The regex implementation is a reference baseline in this repository, not the
  old Qowaiv implementation.
- Results depend on machine, runtime, and BenchmarkDotNet version. Reproduce
  them with the command above.

Source: [`IbanBenchmark.cs`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench/IbanBenchmark.cs)

## Other benchmarks

The same benchmark project also contains measurements for other Qowaiv types,
including amount JSON serialization, decimal rounding, email parsing,
percentage operations, UUID parsing/formatting, and `System.Text.Json`
serialization. See
[`benchmarks/Bench/README.md`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench/README.md)
for the full set of results.

