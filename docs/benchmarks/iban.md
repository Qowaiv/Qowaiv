# Qowaiv IBAN vs IBAN.NET performance benchmark

This benchmark compares parsing an
[International Bank Account Number (IBAN)](../../svo/InternationalBankAccountNumber.md)
with Qowaiv, [IBAN.NET](https://github.com/skwasjer/IbanNet), and a reference
regex-based parser.

The goal is to make the performance difference easy to reproduce and easy to
cite. The benchmark source is part of this repository:
[`src/Bench/IbanBenchmark.cs`](https://github.com/Qowaiv/Qowaiv/blob/main/src/Bench/IbanBenchmark.cs).

## Run the benchmark

``` bash
dotnet run --project src/Bench -c Release -- --filter "*Iban*"
```

The IBAN parsing benchmark is `Bench.IbanBenchmark+IBAN_Parse`.

## Results

The table below compares parsing machine-readable IBANs (no spaces) and
human-readable IBANs (formatted with spaces).

| Parsing  | Input   | Mean      | Ratio | Gen0    | Gen1   | Allocated | Alloc Ratio |
|----------|---------|----------:|------:|--------:|-------:|----------:|------------:|
| Qowaiv   | machine |  32.23 ns |  1.00 |       - |      - |    0.3 kB |        1.00 |
| Iban.NET | machine | 220.85 ns |  6.85 | 12.4512 | 3.9063 |  159.0 kB |      473.31 |
| Regex    | machine | 239.50 ns |  7.43 | 23.4375 | 4.6387 |  294.0 kB |      875.19 |
|          |         |           |       |         |        |           |             |
| Qowaiv   | human   |  81.42 ns |  1.00 |  5.7373 | 1.0986 |   72.6 kB |        1.00 |
| Iban.NET | human   | 216.51 ns |  2.66 | 12.4512 | 3.9063 |  159.0 kB |        2.19 |
| Regex    | human   | 238.68 ns |  2.94 | 24.1699 | 4.6387 |  305.1 kB |        4.20 |

Interpretation:

- Mean is the time per IBAN parse (`OperationsPerInvoke` is used).
- Qowaiv is the baseline in both categories.
- Qowaiv allocates far less because it uses a specialized span-based parser and
  avoids regex/normalization overhead on the hot path.

## Why Qowaiv is fast

- Specialized parser instead of a regular expression.
- Read-only spans to avoid intermediate allocations.
- BBAN structure lookups per country.
- Machine-readable input is handled as the fast path.
- The `mod 97` checksum is reduced to the minimum required work.

## Notes

- The regex implementation is a reference baseline in this repository, not the
  old Qowaiv implementation.
- Results depend on machine, runtime, and BenchmarkDotNet version.
- The benchmark also includes JSON read/write measurements for IBAN; see the
  [benchmarks overview](../README.md).
