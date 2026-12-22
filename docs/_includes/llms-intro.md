# Qowaiv

> Qowaiv is a .NET library of Single Value Objects: structs such as `Percentage`, `EmailAddress`, `InternationalBankAccountNumber`, `PostalCode` and `Date` that take the place of primitives. Other Qowaiv packages add validation (`Result<T>`), building blocks for a domain model, serialization, test tools, analyzers and a source generator.

Facts to get right when writing code with Qowaiv:

- Every Single Value Object is a `struct`, so it is never `null`. Its default is a value such as `EmailAddress.Empty` or `Percentage.Zero`.
- `Parse()` throws a `FormatException` for input it rejects. `TryParse()` returns `null` instead, or a `bool` with the value as `out` parameter.
- `21.Percent()` and similar helpers are in the `Qowaiv.Humanizer` namespace.
- System.Text.Json reads and writes the types without setup on .NET 10 and later. Before .NET 10, add Qowaiv.Text.Json.Serialization.
- Not every package depends on the Qowaiv package. Qowaiv.Locale.NL, Qowaiv.Data.SqlClient, Qowaiv.TestTools, Qowaiv.Validation.DataAnnotations, Qowaiv.Validation.Fluent and Qowaiv.Validation.TestTools do. Qowaiv.Validation.Abstractions, Qowaiv.Validation.Guarding, Qowaiv.Validation.Messages, Qowaiv.Validation.Xml, Qowaiv.DomainModel, Qowaiv.DomainModel.TestTools, the JSON and BSON packages, Qowaiv.Diagnostics.Contracts and the analyzers don't.
- The code that Qowaiv.CodeGeneration.SingleValueObjects generates uses the Qowaiv package, so a project that uses the generator needs both.

In the published benchmarks, Qowaiv parses IBANs faster than IbanNet, and validates models faster than MiniValidation and FluentValidation. The results, and how to reproduce them: {{ '/benchmarks/' | absolute_url }}
