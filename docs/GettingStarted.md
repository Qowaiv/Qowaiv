# Getting started
How to add Qowaiv to a project, and use its Single Value Objects in place of
primitives.

## Install
``` bash
dotnet add package Qowaiv
```

The package targets .NET 10, .NET 11 and .NET Standard 2.0.

## Use them in your model
A Single Value Object takes the place of a `string`, `decimal` or `int`. Its
type says what the value is, and it only holds valid values:

```csharp
using Qowaiv;
using Qowaiv.Globalization;

public sealed record Customer(
    EmailAddress Email,
    PostalCode PostalCode,
    Country Country,
    Percentage Discount);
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
Every Single Value Object is a `struct`, so it is never `null`. Its default is
a meaningful value, such as `EmailAddress.Empty` or `Percentage.Zero`. Types
such as `EmailAddress` also have an unknown value, parsed from `?`:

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
var customer = new Customer(
    EmailAddress.Parse("info@qowaiv.org"),
    PostalCode.Parse("2624 DP"),
    Country.NL,
    12.5m.Percent());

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
