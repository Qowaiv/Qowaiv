# Qowaiv IBAN vs IBAN.NET performance benchmark

This benchmark compares parsing an [IBAN](../../svo/InternationalBankAccountNumber.md)
with Qowaiv, and [IBAN.NET](https://github.com/skwasjer/IbanNet). For reference,
a regex-based parser has been added too.

The goal is to make the performance difference easy to reproduce and easy to
cite. The benchmark source is part of this repository:
[`benchmarks/Bench/IbanBenchmark.cs`](https://github.com/Qowaiv/Qowaiv/blob/main/benchmarks/Bench/IbanBenchmark.cs).

## Results

### Parsing

The table below compares parsing machine-readable IBANs (no spaces) and
human-readable IBANs (formatted with spaces).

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
|--------- |---------- |----------------- |----------:|----------:|------:|-------:|-------:|-------:|----------:|
| Qowaiv   | .NET 10.0 | human readable   | 147.03 ns |  2.840 ns |  1.00 | 0.0061 | 0.0059 |      - |      77 B | 
| Iban.NET | .NET 10.0 | human readable   | 460.94 ns |  9.140 ns |  3.14 | 0.0133 | 0.0125 | 0.0008 |     161 B | 
| Regex    | .NET 10.0 | human readable   | 433.16 ns |  8.649 ns |  2.95 | 0.0250 | 0.0092 | 0.0008 |     309 B | 
|          |           |                  |           |           |       |        |        |        |           | 
| Qowaiv   | .NET 11.0 | human readable   | 156.31 ns |  2.996 ns |  1.00 | 0.0061 | 0.0059 |      - |      77 B | 
| Iban.NET | .NET 11.0 | human readable   | 426.03 ns |  8.468 ns |  2.73 | 0.0131 | 0.0123 | 0.0008 |     161 B | 
| Regex    | .NET 11.0 | human readable   | 422.50 ns |  7.863 ns |  2.70 | 0.0250 | 0.0092 | 0.0008 |     309 B | 
|          |           |                  |           |           |       |        |        |        |           | 
| Qowaiv   | .NET 10.0 | machine readable |  73.48 ns |  1.441 ns |  1.00 | 0.0002 |      - |      - |       3 B | 
| Iban.NET | .NET 10.0 | machine readable | 522.32 ns | 14.733 ns |  7.12 | 0.0133 | 0.0125 | 0.0008 |     161 B | 
| Regex    | .NET 10.0 | machine readable | 432.44 ns |  8.638 ns |  5.89 | 0.0245 | 0.0091 | 0.0009 |     298 B | 
|          |           |                  |           |           |       |        |        |        |           | 
| Qowaiv   | .NET 11.0 | machine readable |  73.69 ns |  1.464 ns |  1.00 | 0.0002 |      - |      - |       3 B | 
| Iban.NET | .NET 11.0 | machine readable | 410.90 ns |  8.108 ns |  5.58 | 0.0131 | 0.0123 | 0.0008 |     161 B | 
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

| Method   | Runtime   | Mean      | Error     | Median    | Ratio | Gen0   | Allocated | 
|--------- |---------- |----------:|----------:|----------:|------:|-------:|----------:|
| Qowaiv   | .NET 10.0 | 132.06 ns |  4.957 ns | 130.79 ns |  1.00 |      - |     106 B | 
| Iban.NET | .NET 10.0 | 459.71 ns | 13.797 ns | 451.50 ns |  3.52 | 0.0100 |     264 B | 
|          |           |           |           |           |       |        |           | 
| Qowaiv   | .NET 11.0 | 130.00 ns |  4.621 ns | 129.50 ns |  1.00 |      - |     106 B | 
| Iban.NET | .NET 11.0 | 427.21 ns | 12.419 ns | 412.19 ns |  3.32 | 0.0100 |     264 B | 

### JSON Serialization

The table below compares serializing an IBAN to a JSON string.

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

| Method   | Runtime   | Mean     | Error    | Ratio | Allocated | 
|--------- |---------- |---------:|---------:|------:|----------:|
| String   | .NET 10.0 | 30.82 ns | 1.358 ns |  1.00 |         - | 
| Qowaiv   | .NET 10.0 | 27.60 ns | 0.972 ns |  0.91 |         - | 
| Iban.NET | .NET 10.0 | 31.57 ns | 1.090 ns |  1.04 |         - | 
|          |           |          |          |       |           | 
| String   | .NET 11.0 | 27.46 ns | 1.080 ns |  1.00 |         - | 
| Qowaiv   | .NET 11.0 | 27.68 ns | 0.954 ns |  1.02 |         - | 
| Iban.NET | .NET 11.0 | 29.67 ns | 1.007 ns |  1.09 |         - | 


### Why Qowaiv is fast

- Specialized parser instead of a regular expression.
- Read-only spans to avoid intermediate allocations.
- BBAN structure lookups per country.
- Machine-readable input is handled as the fast path.
- The `mod 97` checksum is reduced to the minimum required work.
