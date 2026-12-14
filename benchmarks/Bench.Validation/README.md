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
| Validate      | Runtime   | Count | Mean          | Ratio |
|-------------- |---------- |------ |--------------:|------:|
| Qowaiv        | .NET 10.0 | 10    |     14.934 us |  0.47 |
| Fluent        | .NET 10.0 | 10    |     23.649 us |  0.75 |
| MiniValidator | .NET 10.0 | 10    |     32.332 us |  1.00 |
|               |           |       |               |       |
| Qowaiv        | .NET 11.0 | 10    |      8.631 us |  0.25 |
| Fluent        | .NET 11.0 | 10    |     16.249 us |  0.47 |
| MiniValidator | .NET 11.0 | 10    |     35.199 us |  1.00 |
|               |           |       |               |       |
| Qowaiv        | .NET 10.0 | 100   |     39.130 us |  0.18 |
| Fluent        | .NET 10.0 | 100   |     82.957 us |  0.38 |
| MiniValidator | .NET 10.0 | 100   |    216.622 us |  1.00 |
|               |           |       |               |       |
| Qowaiv        | .NET 11.0 | 100   |    109.451 us |  0.38 |
| Fluent        | .NET 11.0 | 100   |    175.939 us |  0.61 |
| MiniValidator | .NET 11.0 | 100   |    303.057 us |  1.00 |
|               |           |       |               |       |
| Qowaiv        | .NET 10.0 | 1000  |    250.557 us |  0.24 |
| Fluent        | .NET 10.0 | 1000  |    622.577 us |  0.61 |
| MiniValidator | .NET 10.0 | 1000  |  1,033.479 us |  1.00 |
|               |           |       |               |       |
| Qowaiv        | .NET 11.0 | 1000  |    226.575 us |  0.24 |
| Fluent        | .NET 11.0 | 1000  |    568.043 us |  0.60 |
| MiniValidator | .NET 11.0 | 1000  |    946.635 us |  1.00 |
|               |           |       |               |       |
| Qowaiv        | .NET 10.0 | 10000 |  2,791.428 us |  0.25 |
| Fluent        | .NET 10.0 | 10000 |  7,271.195 us |  0.64 |
| MiniValidator | .NET 10.0 | 10000 | 11,412.311 us |  1.00 |
|               |           |       |               |       |
| Qowaiv        | .NET 11.0 | 10000 |  2,498.105 us |  0.20 |
| Fluent        | .NET 11.0 | 10000 |  7,902.884 us |  0.64 |
| MiniValidator | .NET 11.0 | 10000 | 12,510.327 us |  1.00 |
