![Qowaiv](design/qowaiv-logo_linkedin_100x060.jpg)

[![Build](https://github.com/Qowaiv/Qowaiv/actions/workflows/build.yaml/badge.svg?branch=main)](https://github.com/Qowaiv/Qowaiv/actions/workflows/build.yaml?query=branch%3Amain)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=Qowaiv_Qowaiv&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=Qowaiv_Qowaiv)
[![Coverage Status](https://coveralls.io/repos/github/Qowaiv/Qowaiv/badge.svg?branch=main)](https://coveralls.io/github/Qowaiv/Qowaiv?branch=main)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE.txt)
[![Code of Conduct](https://img.shields.io/badge/%E2%9D%A4-code%20of%20conduct-blue.svg?style=flat)](CODE_OF_CONDUCT.md)

# Qowaiv
Qowaiv is a library of Single Value Objects for .NET, such as percentages,
IBANs, email addresses, money and postal codes.

``` C#
var price = 100m + 21.Percent(); // 121.00
var iban = InternationalBankAccountNumber.Parse("nl20ingb0001234567");
iban.ToString("F");              // NL20 INGB 0001 2345 67
```

## Documentation
The documentation is on [qowaiv.org](https://qowaiv.org):
* [Getting started](https://qowaiv.org/GettingStarted/)
* [Single Value Objects](https://qowaiv.org/svo/)
* [Validation](https://qowaiv.org/validation/Result/)
* [Analyzer rules](https://qowaiv.org/rules/)
* [Benchmarks](https://qowaiv.org/benchmarks/)

## Packages
| Group         | Package | Version | Downloads | Docs |
|---------------|---------|---------|-----------|------|
| SVOs          | [Qowaiv](https://www.nuget.org/packages/Qowaiv/) | ![v](https://img.shields.io/nuget/v/Qowaiv) | ![d](https://img.shields.io/nuget/dt/Qowaiv) | [docs](https://qowaiv.org/svo/) |
| SVOs          | [Qowaiv.Locale.NL](https://www.nuget.org/packages/Qowaiv.Locale.NL/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Locale.NL) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Locale.NL) | [docs](https://qowaiv.org/locale/nl/) |
| Serialization | [Qowaiv.Text.Json.Serialization](https://www.nuget.org/packages/Qowaiv.Text.Json.Serialization/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Text.Json.Serialization) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Text.Json.Serialization) | [docs](https://qowaiv.org/json/Qowaiv.Text.Json.Serialization/) |
| Serialization | [Qowaiv.Json.Newtonsoft](https://www.nuget.org/packages/Qowaiv.Json.Newtonsoft/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Json.Newtonsoft) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Json.Newtonsoft) | [docs](https://qowaiv.org/json/Qowaiv.Json.Newtonsoft/) |
| Serialization | [Qowaiv.Bson.MongoDB](https://www.nuget.org/packages/Qowaiv.Bson.MongoDB/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Bson.MongoDB) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Bson.MongoDB) | [docs](https://qowaiv.org/json/Qowaiv.Bson.MongoDB/) |
| Serialization | [Qowaiv.Data.SqlClient](https://www.nuget.org/packages/Qowaiv.Data.SqlClient/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Data.SqlClient) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Data.SqlClient) | [docs](https://qowaiv.org/sql-client/) |
| Validation    | [Qowaiv.Validation.Abstractions](https://www.nuget.org/packages/Qowaiv.Validation.Abstractions/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Validation.Abstractions) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Validation.Abstractions) | [docs](https://qowaiv.org/validation/Result/) |
| Validation    | [Qowaiv.Validation.DataAnnotations](https://www.nuget.org/packages/Qowaiv.Validation.DataAnnotations/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Validation.DataAnnotations) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Validation.DataAnnotations) | [docs](https://qowaiv.org/validation/data-annotation/) |
| Validation    | [Qowaiv.Validation.Fluent](https://www.nuget.org/packages/Qowaiv.Validation.Fluent/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Validation.Fluent) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Validation.Fluent) | [docs](https://qowaiv.org/validation/Fluent/) |
| Validation    | [Qowaiv.Validation.Guarding](https://www.nuget.org/packages/Qowaiv.Validation.Guarding/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Validation.Guarding) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Validation.Guarding) | [docs](https://qowaiv.org/validation/Guarding/) |
| Validation    | [Qowaiv.Validation.Messages](https://www.nuget.org/packages/Qowaiv.Validation.Messages/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Validation.Messages) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Validation.Messages) | [docs](https://qowaiv.org/validation/ValidationMessage/#messages-that-are-exceptions) |
| Validation    | [Qowaiv.Validation.Xml](https://www.nuget.org/packages/Qowaiv.Validation.Xml/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Validation.Xml) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Validation.Xml) | [docs](https://qowaiv.org/validation/Xsd/) |
| Domain model  | [Qowaiv.DomainModel](https://www.nuget.org/packages/Qowaiv.DomainModel/) | ![v](https://img.shields.io/nuget/v/Qowaiv.DomainModel) | ![d](https://img.shields.io/nuget/dt/Qowaiv.DomainModel) | [docs](https://qowaiv.org/domain-model/) |
| Test tools    | [Qowaiv.TestTools](https://www.nuget.org/packages/Qowaiv.TestTools/) | ![v](https://img.shields.io/nuget/v/Qowaiv.TestTools) | ![d](https://img.shields.io/nuget/dt/Qowaiv.TestTools) | [docs](https://qowaiv.org/test-tools/HashCodes/) |
| Test tools    | [Qowaiv.Validation.TestTools](https://www.nuget.org/packages/Qowaiv.Validation.TestTools/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Validation.TestTools) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Validation.TestTools) | [docs](https://qowaiv.org/validation/TestTools/) |
| Test tools    | [Qowaiv.DomainModel.TestTools](https://www.nuget.org/packages/Qowaiv.DomainModel.TestTools/) | ![v](https://img.shields.io/nuget/v/Qowaiv.DomainModel.TestTools) | ![d](https://img.shields.io/nuget/dt/Qowaiv.DomainModel.TestTools) | [docs](https://qowaiv.org/domain-model/#testing-aggregates) |
| Analyzers     | [Qowaiv.Analyzers.CSharp](https://www.nuget.org/packages/Qowaiv.Analyzers.CSharp/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Analyzers.CSharp) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Analyzers.CSharp) | [rules](https://qowaiv.org/rules/) |
| Analyzers     | [Qowaiv.CodeGeneration.SingleValueObjects](https://www.nuget.org/packages/Qowaiv.CodeGeneration.SingleValueObjects/) | ![v](https://img.shields.io/nuget/v/Qowaiv.CodeGeneration.SingleValueObjects) | ![d](https://img.shields.io/nuget/dt/Qowaiv.CodeGeneration.SingleValueObjects) | [docs](https://qowaiv.org/StronglyTypedId/) |
| Analyzers     | [Qowaiv.Diagnostics.Contracts](https://www.nuget.org/packages/Qowaiv.Diagnostics.Contracts/) | ![v](https://img.shields.io/nuget/v/Qowaiv.Diagnostics.Contracts) | ![d](https://img.shields.io/nuget/dt/Qowaiv.Diagnostics.Contracts) | [README](src/Qowaiv.Diagnostics.Contracts/README.md) |

## Building
Build and test with the .NET SDK version in [global.json](global.json):

``` bash
dotnet build qowaiv.slnx --configuration Release
dotnet test --solution qowaiv.slnx --configuration Release --no-build
```

[ARCHITECTURE.md](ARCHITECTURE.md) has the design decisions for contributors.

