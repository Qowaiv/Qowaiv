# Qowaiv (static code) analyzers
Contains [Roslyn](https://docs.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/) (static code) [diagnostic analyzers](https://docs.microsoft.com/en-us/dotnet/api/microsoft.codeanalysis.diagnostics.diagnosticanalyzer).

## Rules
* [**QW0001** - Use a testable Time Provider](https://qowaiv.org/rules/QW0001)
* [**QW0002** - Parsing string literals should not fail](https://qowaiv.org/rules/QW0002)
* [**QW0003** - Decorate pure functions](https://qowaiv.org/rules/QW0003)
* [**QW0004** - Characters with Trojan Horse potential are not allowed](https://qowaiv.org/rules/QW0004)
* [**QW0005** - Seal concrete classes unless designed for inheritance](https://qowaiv.org/rules/QW0005)
* [**QW0006** - Only unsealed concrete classes should be decorated as inheritable](https://qowaiv.org/rules/QW0006)
* [**QW0007** - Use file-scoped namespace declarations](https://qowaiv.org/rules/QW0007)
* [**QW0008** - Define properties as not-nullable for types with a defined empty state](https://qowaiv.org/rules/QW0008)
* [**QW0009** - Define properties as not-nullable for enums with a defined none/empty value](https://qowaiv.org/rules/QW0009)
* [**QW0010** - Use System.DateOnly instead of Qowaiv.Date](https://qowaiv.org/rules/QW0010)
* [**QW0011** - Define properties as immutables](https://qowaiv.org/rules/QW0011)
* [**QW0012** - Use immutable types for properties](https://qowaiv.org/rules/QW0012)
* [**QW0013** - Use Qowaiv decimal rounding](https://qowaiv.org/rules/QW0013)
* [**QW0014** - Define global using statements separately](https://qowaiv.org/rules/QW0014)
* [**QW0015** - Define global using statements in single file](https://qowaiv.org/rules/QW0015)
* [**QW0016** - Prefer regular over positional properties](https://qowaiv.org/rules/QW0016)
* [**QW0017** - Apply arithmetic operations on non-nullables only](https://qowaiv.org/rules/QW0017)
* [**QW0018** - Use Qowaiv.Clock.TimeProvider](https://qowaiv.org/rules/QW0018)
* [**QW0019** - Prefer XML to LINQ over DOM](https://qowaiv.org/rules/QW0019)
* [**QW0020** - Prefer System.Text.Json over Newtonsoft.Json](https://qowaiv.org/rules/QW0020)
* [**QW0021** - Use leading zeros to define date constants](https://qowaiv.org/rules/QW0021)
* [**QW0022** - Use compliant GUID literals](https://qowaiv.org/rules/QW0022)
* [**QW0023** - Provide GUID values](https://qowaiv.org/rules/QW0023)
* [**QW0024** - Create GUID's using Guid.Parse or Guid.Empty](https://qowaiv.org/rules/QW0024)
* [**QW0025** - Use compliant UUID literals](https://qowaiv.org/rules/QW0025)
* [**QW0026** - Provide UUID values](https://qowaiv.org/rules/QW0026)
* [**QW0027** - Create UUID's using Uuid.Parse or Uuid.Empty](https://qowaiv.org/rules/QW0027)
* [**QW0028** - Prefer strongly typed identifiers over GUIDs](https://qowaiv.org/rules/QW0028)
* [**QW0029** - Prefer strongly typed identifiers over primitives](https://qowaiv.org/rules/QW0029)
* [**QW0030** - Prefer single value objects over data annotations](https://qowaiv.org/rules/QW0030)
* [**QW0031** - Format amount literals](https://qowaiv.org/rules/QW0031)
* [**QW0032** - Round converted double values](https://qowaiv.org/rules/QW0032)

### Data Annotation rules
* [**QW0100** - Define only one Required attribute](https://qowaiv.org/rules/QW0100)
* [**QW0101** - Required attribute cannot invalidate value types](https://qowaiv.org/rules/QW0101)
* [**QW0102** - Use compliant validation attributes](https://qowaiv.org/rules/QW0102)
* [**QW0103** - Decorate validation attributes](https://qowaiv.org/rules/QW0103)
* [**QW0104** - Use validates attribute on validation attributes only](https://qowaiv.org/rules/QW0104)

## Code fixes
* Use Qowaiv.Clock ([QW0001](https://qowaiv.org/rules/QW0001), [S6354](https://rules.sonarsource.com/csharp/RSPEC-6354))
* Seal class ([QW0005](https://qowaiv.org/rules/QW0005))
* Change property type to not-nullable ([QW0008](https://qowaiv.org/rules/QW0008), [QW0009](https://qowaiv.org/rules/QW0009))
* Change type System.DateOnly ([QW0010](https://qowaiv.org/rules/QW0010))
* Apply suggestions of obsolete code attribute [CS0618, CS0619](https://qowaiv.org/rules/ObsoleteCode))
* Use Qowaiv round extensions ([QW0013](https://qowaiv.org/rules/QW0013))
* Convert positional properties ([QW0016](https://qowaiv.org/rules/QW0016))
* Use Qowaiv.Clock.TimeProvider ([QW0018](https://qowaiv.org/rules/QW0018))
* Add leading zero(s) ([QW0021](https://qowaiv.org/rules/QW0021))
* Generate GUIDs ([QW0022](https://qowaiv.org/rules/QW0022), [QW0023](https://qowaiv.org/rules/QW0023), [QW0024](https://qowaiv.org/rules/QW0024))
* Format amount literals ([QW0031](https://qowaiv.org/rules/QW0031))
* Use decimal suffix ([QW0032](https://qowaiv.org/rules/QW0032))

## Configuration
Some of the rules are not intended for (unit) test code. Unit tests that set
`IsTestProject` to `true` are excluded. When setting `IsTestProject` is undesirable,
a project can set `IsTestCode` to `true` instead. It is worth to
mention that only a subset of the rules is considered irrelevant for test code,
the rest is always executed.
