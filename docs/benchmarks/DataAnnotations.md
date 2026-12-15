# Qowaiv Data Annotations Validation vs. MiniValidation vs. FluentValidation performance benchmark

Microsoft's [data annotations](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations)
allow for decorating models to define their constraints/invariants. Although
using [SVOs](../svo/README.md) can reduce the need to use data annotations
dramatically, it still has its role.

Microsoft's own implementation is limited (it does not support nesting) and
considered slow, and [MiniValidation](https://github.com/DamianEdwards/MiniValidation)
is considered a better and fast alternative. However, these benchmarks show that
`Qowaiv.Validation.DataAnnotations.DataAnnotationsValidator` is way faster.

[FluentValidation](https://fluentvalidation.net) allows separating the
validation constraints from the model, and is the best choice when dealing with
constraints between different parts of the model.

## Results

The table below compares validating a complex model with more than 50 different
entities, which have multiple properties of which most are annotated with at
at least one `[Validation]` attribute.

| Method           | Runtime   | Categories  | Mean         | Error       | Median       | Ratio | Gen0    | Gen1   | Gen2   | Allocated |
|----------------- |---------- |------------ |-------------:|------------:|-------------:|------:|--------:|-------:|-------:|----------:|
| Qowaiv           | .NET 10.0 | Complex     |  33,583.6 ns | 2,163.16 ns |  34,208.8 ns |  1.00 |  1.2207 |      - |      - |   15640 B |
| MiniValidation   | .NET 10.0 | Complex     |  66,567.4 ns |   882.92 ns |  66,504.2 ns |  2.04 |  4.7607 |      - |      - |   60246 B |
| FluentValidation | .NET 10.0 | Complex     | 120,138.4 ns | 2,357.25 ns | 119,429.1 ns |  3.69 | 14.8926 |      - |      - |  187988 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 11.0 | Complex     |  29,180.4 ns |   549.67 ns |  28,955.8 ns |  1.00 |  1.2207 |      - |      - |   15640 B |
| MiniValidation   | .NET 11.0 | Complex     |  67,322.1 ns | 1,324.20 ns |  67,014.4 ns |  2.31 |  4.7607 |      - |      - |   60246 B |
| FluentValidation | .NET 11.0 | Complex     | 124,679.9 ns | 2,460.29 ns | 124,824.6 ns |  4.28 | 14.8926 | 0.1221 |      - |  187915 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 10.0 | NotCircular |     177.8 ns |     3.52 ns |     177.0 ns |  1.00 |  0.0285 |      - |      - |     360 B |
| MiniValidation   | .NET 10.0 | NotCircular |   1,339.9 ns |    10.87 ns |   1,342.5 ns |  7.55 |  0.1391 | 0.0422 | 0.0281 |    1571 B |
| FluentValidation | .NET 10.0 | NotCircular |     361.7 ns |     7.20 ns |     358.5 ns |  2.04 |  0.0781 | 0.0004 |      - |     981 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 11.0 | NotCircular |     160.9 ns |     3.06 ns |     160.0 ns |  1.00 |  0.0285 |      - |      - |     360 B |
| MiniValidation   | .NET 11.0 | NotCircular |   1,309.4 ns |    26.07 ns |   1,315.5 ns |  8.15 |  0.1391 | 0.0422 | 0.0281 |    1571 B |
| FluentValidation | .NET 11.0 | NotCircular |     507.4 ns |     6.75 ns |     508.3 ns |  3.16 |  0.0781 | 0.0004 |      - |     981 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 10.0 | Small       |     563.6 ns |    11.16 ns |     564.4 ns |  1.00 |  0.0531 | 0.0258 | 0.0195 |     540 B |
| MiniValidation   | .NET 10.0 | Small       |   1,817.4 ns |    61.71 ns |   1,744.6 ns |  3.23 |  0.1516 | 0.0484 | 0.0281 |    1740 B |
| FluentValidation | .NET 10.0 | Small       |     931.3 ns |    17.30 ns |     931.7 ns |  1.65 |  0.1500 |      - |      - |    1884 B |
|                  |           |             |              |             |              |       |         |        |        |           |
| Qowaiv           | .NET 11.0 | Small       |     594.3 ns |    12.37 ns |     591.3 ns |  1.00 |  0.0535 | 0.0250 | 0.0199 |     540 B |
| MiniValidation   | .NET 11.0 | Small       |   1,792.6 ns |    35.35 ns |   1,796.5 ns |  3.03 |  0.1500 | 0.0438 | 0.0281 |    1740 B |
| FluentValidation | .NET 11.0 | Small       |     687.3 ns |    12.74 ns |     681.6 ns |  1.16 |  0.1500 |      - |      - |    1884 B |

### Why Qowaiv is fast

- Annotations are resolved once per type and cached, not per validation or per
  property.
- Member getters are precompiled, so no per-property reflection happens while
  validating.
- A single `ValidationContext` is reused when the attributes do not need one.
- The circular-reference tracker is only created for models that can be
  circular.
- Attributes work directly on `object` values, avoiding generic dispatch and
  LINQ on the hot path.
- Member paths are not allocated in seperate strings unless a validation message
  is generated. This safes a lot of string allocations.
