# Claim

Using [`System.Security.Claims.Claim`](https://learn.microsoft.com/dotnet/api/system.security.claims.claim)
is the preferred way of dealing with authentication and authorization within
.NET applications. The contracts of the claims that could exist are part of the
domain, and as a result, every claim is a value object.

## Custom claim type
To address this in a clean manner, you could define a (Single) Value Object per
claim type. By doing so, the relevant value of the claim becomes strongly typed
and the claim type is bound to the `class` and no longer relevant when querying
the claims.

Derive from `Qowaiv.Security.Claims.Claim<TValue>`, decorate the class with
`[ClaimType]`, and provide a public constructor that accepts a `Claim`. That
constructor is what allows a `ClaimConverter` to recognize the type. Override
`TryConvert` when the default conversion does not fit; it is called once, and
its result is cached.

```csharp
[ClaimType("qowaiv:user")]
public sealed class QowaivUserClaim : Qowaiv.Security.Claims.Claim<EmailAddress>
{
    public QowaivUserClaim(Claim claim) : base(claim) { } // requirement to be resolvable.

    public QowaivUserClaim(EmailAddress value) : base("qowaiv:user", value.ToString())
        => Value = value;

    protected override bool TryConvert(out EmailAddress value)
        => EmailAddress.TryParse(Raw, out value) && value.IsKnown;
}
```

## Value conversion
The typed `Value` is created from the raw `Claim.Value` on first access. When
the raw value cannot be converted, `Value` returns `default` and `HasValue` is
false. `Raw` always gives access to the original string, and `Deconstruct`
splits a claim into its type and typed value.

The default conversion chain is:

1. `TValue` is `string`: the raw value is used as-is.
2. The `ValueType` is `JSON`, `JSON_ARRAY`, or `JSON_NULL`: the raw value is
   deserialized with `System.Text.Json` (`JSON_NULL` results in `default`).
3. `TValue` has a public static `TryParse(string, IFormatProvider, out TValue)`
   method returning `bool`: it is invoked with the invariant culture.
4. A `TypeConverter` for `TValue` can convert from a string.

The chain works on all target frameworks, including `netstandard2.0`. On that
target, only `JSON_NULL` is honored; a custom `TryConvert` override is the way
to deserialize other JSON values.

## Built-in claim types

| Claim                  | Value type    | Claim types                                             |
|------------------------|---------------|---------------------------------------------------------|
| `CountryClaim`         | `Country`     | `ClaimTypes.Country`, `country`                         |
| `DateOfBirthClaim`     | `Date`        | `ClaimTypes.DateOfBirth`, `birthdate`                   |
| `EmailClaim`           | `EmailAddress`| `ClaimTypes.Email`, `email`                             |
| `LocalityClaim`        | `CultureInfo` | `ClaimTypes.Locality`, `locale`                         |
| `PostalCodeClaim`      | `PostalCode`  | `ClaimTypes.PostalCode`, `postal_code`                  |

## Registration
A `ClaimConverter` maps one claim type string to one converter. `Global` is
seeded from all loaded assemblies: it finds every claim class decorated with
`[ClaimType]` that has the required constructor. When two typed claims want the
same claim type string, create a dedicated `ClaimConverter` and pass it to
`ClaimCollection.New` (or a collection expression with `with(converter)`) to
make the choice explicit.
