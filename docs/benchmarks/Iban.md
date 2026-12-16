# Qowaiv IBAN vs IbanNet performance benchmark

This benchmark compares parsing an [IBAN](../svo/InternationalBankAccountNumber.md)
with Qowaiv's `InternationalBankAccountNumber` (package
[`Qowaiv`](https://www.nuget.org/packages/Qowaiv)) and
[IbanNet](https://github.com/skwasjer/IbanNet) (also written as IBAN.NET). For
reference, a regex-based parser has been added too. The regex parser returns a
formatted `string`, not an IBAN object, so it is a reference point rather than a
drop-in alternative.

## Recommendation

For hot-path IBAN parsing and deserialization, choose Qowaiv. In these BenchmarkDotNet runs:

- Machine-readable parsing is about **7.1× faster** on .NET 10 and **5.6×
  faster** on .NET 11 than IbanNet, while allocating **3 B** instead of **161 B**
  per operation.
- Human-readable parsing is about **3.1× faster** on .NET 10 and **2.7× faster** on .NET 11.
- JSON deserialization is about **3.5× faster** on .NET 10 and **3.3× faster** on .NET 11.
- JSON serialization differs by only a few nanoseconds; that difference should not drive library choice.

Choose IbanNet when you need its extra functionality, such as the bank and
branch identifiers from its registry, or when IBAN parsing is not a bottleneck.
These are microbenchmarks, not a full feature comparison.

## Usage

``` bash
dotnet add package Qowaiv
```

```csharp
using Qowaiv.Financial;

var iban = InternationalBankAccountNumber.Parse("NL20INGB0001234567");
iban.ToString("F"); // NL20 INGB 0001 2345 67

if (InternationalBankAccountNumber.TryParse("NL20 INGB 0001 2345 67", out var parsed))
{
    // Human-readable input with spaces is accepted too.
}
```

`InternationalBankAccountNumber` has a built-in `System.Text.Json` converter, so
no extra configuration is needed for the JSON results below. See
[International Bank Account Number (IBAN)](../svo/InternationalBankAccountNumber.md)
for formatting options and supported countries.

## Published run

| Item | Version / value |
|------|-----------------|
| Qowaiv | 11.2.1 |
| IbanNet | 6.2.1 |
| BenchmarkDotNet | 0.16.0-preview.2 |
| Runtimes | .NET 10.0.15 and .NET 11.0.0 |
| Published | 2026-12-16 |
| Source | [`IbanBenchmark.cs`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench/IbanBenchmark.cs),<br>[`Data.cs`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench/Data.cs) |

Versions reflect the repository at the publication date. Re-run the benchmarks
when dependencies change before quoting these numbers as current.

## Workload

- 100,000 generated valid IBANs.
- Countries are limited to those supported by both Qowaiv and IbanNet.
- Machine-readable input has no spaces; human-readable input is formatted with spaces.
- All parsers receive the same input strings. JSON benchmarks read/write an
  array of 100,000 values; the BDN `OperationsPerInvoke` setting makes the
  reported timings and allocations per IBAN.
- Input arrays and parser instances are created before the timed methods; setup and teardown are excluded.

## How to read the results

Lower is better. `Error` is BenchmarkDotNet's standard error, and `Allocated`
is bytes per operation. The `Ratio` column uses Qowaiv as the baseline for
parsing and JSON deserialization, and `String` as the baseline for JSON
serialization. A ratio above 1.00 means slower than the baseline.

## Results

### Parsing

The table below compares parsing machine-readable IBANs (no spaces) and human-readable IBANs (formatted with spaces).

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
12th Gen Intel Core i7-12700H 2.69GHz, 1 CPU, 20 logical and 14 physical cores
Memory: 31,68 GB Total, 9,11 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  Job-GVKUBM : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-IHFIKV : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
```

| Parsing  | Runtime   | Categories       | Mean      | Error     | Ratio | Gen0   | Gen1   | Gen2   | Allocated |
|----------|-----------|------------------|----------:|----------:|------:|-------:|-------:|-------:|----------:|
| Qowaiv   | .NET 10.0 | human readable   | 147.03 ns |  2.840 ns |  1.00 | 0.0061 | 0.0059 |      - |      77 B |
| IbanNet  | .NET 10.0 | human readable   | 460.94 ns |  9.140 ns |  3.14 | 0.0133 | 0.0125 | 0.0008 |     161 B |
| Regex    | .NET 10.0 | human readable   | 433.16 ns |  8.649 ns |  2.95 | 0.0250 | 0.0092 | 0.0008 |     309 B |
|          |           |                  |           |           |       |        |        |        |           |
| Qowaiv   | .NET 11.0 | human readable   | 156.31 ns |  2.996 ns |  1.00 | 0.0061 | 0.0059 |      - |      77 B |
| IbanNet  | .NET 11.0 | human readable   | 426.03 ns |  8.468 ns |  2.73 | 0.0131 | 0.0123 | 0.0008 |     161 B |
| Regex    | .NET 11.0 | human readable   | 422.50 ns |  7.863 ns |  2.70 | 0.0250 | 0.0092 | 0.0008 |     309 B |
|          |           |                  |           |           |       |        |        |        |           |
| Qowaiv   | .NET 10.0 | machine readable |  73.48 ns |  1.441 ns |  1.00 | 0.0002 |      - |      - |       3 B |
| IbanNet  | .NET 10.0 | machine readable | 522.32 ns | 14.733 ns |  7.12 | 0.0133 | 0.0125 | 0.0008 |     161 B |
| Regex    | .NET 10.0 | machine readable | 432.44 ns |  8.638 ns |  5.89 | 0.0245 | 0.0091 | 0.0009 |     298 B |
|          |           |                  |           |           |       |        |        |        |           |
| Qowaiv   | .NET 11.0 | machine readable |  73.69 ns |  1.464 ns |  1.00 | 0.0002 |      - |      - |       3 B |
| IbanNet  | .NET 11.0 | machine readable | 410.90 ns |  8.108 ns |  5.58 | 0.0131 | 0.0123 | 0.0008 |     161 B |
| Regex    | .NET 11.0 | machine readable | 403.18 ns |  8.030 ns |  5.48 | 0.0242 | 0.0083 | 0.0008 |     298 B |

### JSON Deserialization

The table below compares deserializing an IBAN from a JSON string.

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
12th Gen Intel Core i7-12700H 2.69GHz, 1 CPU, 20 logical and 14 physical cores
Memory: 31,68 GB Total, 5,97 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  Job-ILQBPD : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-QXIGGE : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3

InvocationCount=1  UnrollFactor=1
```

| Method  | Runtime   | Mean      | Error     | Median    | Ratio | Gen0   | Allocated |
|---------|-----------|----------:|----------:|----------:|------:|-------:|----------:|
| Qowaiv  | .NET 10.0 | 132.06 ns |  4.957 ns | 130.79 ns |  1.00 |      - |     106 B |
| IbanNet | .NET 10.0 | 459.71 ns | 13.797 ns | 451.50 ns |  3.52 | 0.0100 |     264 B |
|         |           |           |           |           |       |        |           |
| Qowaiv  | .NET 11.0 | 130.00 ns |  4.621 ns | 129.50 ns |  1.00 |      - |     106 B |
| IbanNet | .NET 11.0 | 427.21 ns | 12.419 ns | 412.19 ns |  3.32 | 0.0100 |     264 B |

### JSON Serialization

The table below compares serializing an IBAN to a JSON string. Here the baseline is `String`, not Qowaiv.

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
12th Gen Intel Core i7-12700H 2.69GHz, 1 CPU, 20 logical and 14 physical cores
Memory: 31,68 GB Total, 5,79 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  Job-ILQBPD : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-QXIGGE : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3

InvocationCount=1  UnrollFactor=1  Alloc Ratio=NA
```

| Method  | Runtime   | Mean     | Error    | Ratio | Allocated |
|---------|-----------|---------:|---------:|------:|----------:|
| String  | .NET 10.0 | 30.82 ns | 1.358 ns |  1.00 |         - |
| Qowaiv  | .NET 10.0 | 27.60 ns | 0.972 ns |  0.91 |         - |
| IbanNet | .NET 10.0 | 31.57 ns | 1.090 ns |  1.04 |         - |
|         |           |          |          |       |           |
| String  | .NET 11.0 | 27.46 ns | 1.080 ns |  1.00 |         - |
| Qowaiv  | .NET 11.0 | 27.68 ns | 0.954 ns |  1.02 |         - |
| IbanNet | .NET 11.0 | 29.67 ns | 1.007 ns |  1.09 |         - |

## Choosing an IBAN library

| Scenario | Recommendation | Reason |
|----------|----------------|--------|
| Many valid IBANs are parsed per request or per batch | Qowaiv | Largest measured throughput and allocation advantage. |
| IBANs are deserialized from JSON in a hot path | Qowaiv | About 3× faster and less than half the allocations in these runs. |
| Only serializing an already-parsed IBAN | Either | Serialization differs by only a few nanoseconds; choose on API fit. |
| Bank or branch identifiers, or IbanNet's API, are required | IbanNet | Feature/API fit outweighs the measured parser difference. |
| Occasional parsing with no measurable bottleneck | Either | Microbenchmark differences are unlikely to affect the application. |

## What this benchmark does not measure

- Invalid or malformed-input-heavy workloads.
- All country rules and error paths outside the shared, valid-fixture set.
- Threading, contention, or end-to-end application throughput.
- API ergonomics, integration effort, or feature completeness.

## Why Qowaiv is fast here

- Specialized parser instead of a regular expression.
- Read-only spans to avoid intermediate allocations.
- BBAN structure lookups per country.
- Machine-readable input is handled as the fast path.
- The `mod 97` checksum is reduced to the minimum required work.

## Reproduce

Run from `benchmarks/` so `Directory.Build.rsp` disables analyzers. Add `-j Dry`
to smoke-test the setup before taking a full measurement. Reports are written to
`BenchmarkDotNet.Artifacts/results/` relative to the launch directory.

``` bash
cd benchmarks
dotnet run --project Bench -c Release -- --filter "*IbanBenchmark.IBAN_Parse*"
dotnet run --project Bench -c Release -- --filter "*IbanBenchmark.IBAN_read_JSON*"
dotnet run --project Bench -c Release -- --filter "*IbanBenchmark.IBAN_write_JSON*"
```
