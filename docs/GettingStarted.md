# Getting started
How to add Qowaiv to a project, and use its Single Value Objects in place of
primitives.

## Install
Qowaiv is a family of packages. The Single Value Objects are in the core
package, `Qowaiv`, which targets .NET 10, .NET 11 and .NET Standard 2.0:

``` bash
dotnet add package Qowaiv
```

Add the others as you need them:
* More Single Value Objects: `Qowaiv.Locale.NL`, for Dutch types.
* Serialization and SQL: `Qowaiv.Text.Json.Serialization`,
  `Qowaiv.Json.Newtonsoft`, `Qowaiv.Bson.MongoDB` and `Qowaiv.Data.SqlClient`.
* Validation: `Qowaiv.Validation.Abstractions`, `.DataAnnotations`, `.Fluent`,
  `.Guarding`, `.Messages` and `.Xml`.
* Domain model: `Qowaiv.DomainModel`.
* Test tools: `Qowaiv.TestTools`, `Qowaiv.Validation.TestTools` and
  `Qowaiv.DomainModel.TestTools`.
* Analyzers and code generation: `Qowaiv.Analyzers.CSharp`,
  `Qowaiv.CodeGeneration.SingleValueObjects` and `Qowaiv.Diagnostics.Contracts`.

The [package table](index.html#packages) links to each package's page.

## Use them in your model
A Single Value Object encapsulates a primitive (such as a `string`, `decimal`
or `int`). By doing so, it helps us tell the story of our code.

> Encapsulation helps us reason about our code. In well-encapsulated code, there
> are fewer paths to follow as you try to understand it. It isn't an end in
> itself; it is a tool for understanding.
>
> — Michael C. Feathers

For example, a customer:

```csharp
using Qowaiv;
using Qowaiv.Globalization;

public sealed record Customer
{
    public required EmailAddress Email { get; init; }
    public required PostalCode PostalCode { get; init; }
    public required Country Country { get; init; }
    public Percentage Discount { get; init; }
}
```

## Create values
`Parse()` throws a `FormatException` for input it rejects. `TryParse()` returns
`null` instead, or a `bool` with the value as `out` parameter:

```csharp
var discount = Percentage.Parse("12.5%");          // 12.5%
var email = EmailAddress.TryParse("not an email"); // null

if (PostalCode.TryParse("2624 DP", out var postalCode))
{
    // postalCode is 2624DP
}

Percentage.Parse("twelve"); // FormatException: Not a valid percentage
```

Parsing uses the current culture, unless you pass one:

```csharp
var dutch = Percentage.Parse("12,5%", new CultureInfo("nl-NL")); // 12.5%
```

Some values have a shorter way. `Percent()` is in the `Qowaiv.Humanizer`
namespace:

```csharp
using Qowaiv.Humanizer;

var vat = 21.Percent(); // 21%
var country = Country.NL;
```

## Empty and unknown
Every Single Value Object is a `struct`, so it is never `null`. As we cannot
prevent `default` initialization, a Single Value Object must have a meaningful
default, such as `EmailAddress.Empty` or `Percentage.Zero`. Types such as
`EmailAddress` also have an unknown value, parsed from `?`:

```csharp
var none = default(EmailAddress);      // EmailAddress.Empty
var empty = EmailAddress.Parse("");    // empty.IsEmpty() is true
var unknown = EmailAddress.Parse("?"); // unknown.IsUnknown() is true
var zero = default(Percentage);        // Percentage.Zero
```

## Calculate and compare
Each type has the operators that make sense for it:

```csharp
var price = 100m;
var vat = 21.Percent();

var total = price + vat;         // 121.00
var tax = price * vat;           // 21.00
var rest = vat.Complement();     // 79%
var lower = vat < 25.Percent();  // true
```

## Format
Single Value Objects implement
[`IFormattable`](https://learn.microsoft.com/dotnet/api/system.iformattable), so
`ToString()` takes a format and a culture. Labels, such as the names of
countries, come in 14 languages:

```csharp
var discount = 12.5m.Percent();
discount.ToString();                              // 12.5%
discount.ToString(new CultureInfo("nl-NL"));      // 12,5%
discount.ToString("0.0‰");                        // 125.0‰

PostalCode.Parse("2624DP").ToString("NL");        // 2624 DP
Country.NL.GetDisplayName(new CultureInfo("nl")); // Nederland
```

## Serialize
On .NET 10 and later, System.Text.Json reads and writes Single Value Objects
without any setup:

```csharp
var customer = new Customer
{
    Email = EmailAddress.Parse("info@qowaiv.org"),
    PostalCode = PostalCode.Parse("2624 DP"),
    Country = Country.NL,
    Discount = 12.5m.Percent(),
};

var json = JsonSerializer.Serialize(customer);
// {"Email":"info@qowaiv.org","PostalCode":"2624DP","Country":"NL","Discount":"12.5%"}

var copy = JsonSerializer.Deserialize<Customer>(json); // equal to customer
```

Other frameworks have a package of their own:
* [Qowaiv.Text.Json.Serialization](json/Qowaiv.Text.Json.Serialization.md):
  System.Text.Json before .NET 10.
* [Qowaiv.Json.Newtonsoft](json/Qowaiv.Json.Newtonsoft.md): Newtonsoft.Json.
* [Qowaiv.Bson.MongoDB](json/Qowaiv.Bson.MongoDB.md): MongoDB.
* [Qowaiv.Data.SqlClient](sql-client/README.md): SQL parameters.

## Next steps
* [Single Value Objects](svo/index.html): every type, in groups.
* [Strongly typed IDs](StronglyTypedId.md), and
  [your own Single Value Objects](CustomSingleValueObject.md).
* [Validation](validation/Result.md): `Result<T>` and validators.
* [Analyzer rules](rules/README.md): the checks of Qowaiv.Analyzers.CSharp.
* [Packages](index.html#packages): every Qowaiv package.
