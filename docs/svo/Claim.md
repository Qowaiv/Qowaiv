# Claims

[System.Security.Claims.Claim](https://learn.microsoft.com/dotnet/api/system.security.claims.claim)
is the preferred way of dealing with authentication and authorization within
.NET applications. Qowaiv adds typed claims, so the value is parsed once and
exposed as a strongly typed `Value`.

## Typed claims

Derive from `Qowaiv.Security.Claims.Claim<TValue>`. The raw claim value is
available as `Raw`; `Value` gives the converted value and `HasValue` indicates
whether conversion succeeded and the value is considered valid.

The default conversion tries, in order: a direct string value, JSON
deserialization for `JSON`/`JSON_ARRAY`/`JSON_NULL` value types, a public static
`TryParse(string, IFormatProvider, out TValue)` method (invariant culture), and
a `TypeConverter` that can convert from string. Override `TryConvert` to
customize conversion, and override `IsValid` to reject values such as
`Unknown`/empty.

## Built-in claims

| Claim              | Value type      | Claim type(s)                             |
|--------------------|-----------------|-------------------------------------------|
| `CountryClaim`     | `Country`       | `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/country`, `country` |
| `DateOfBirthClaim` | `Date`          | `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/dateofbirth`, `birthdate` |
| `EmailClaim`       | `EmailAddress`  | `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress`, `email` |
| `LocalityClaim`    | `CultureInfo`   | `locale`                                  |
| `PostalCodeClaim`  | `PostalCode`    | `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/postalcode`, `postal_code` |

## Querying claims

Use the LINQ extensions on `IEnumerable<Claim>` to find and convert claims:

``` csharp
ClaimsIdentity identity = ...;

EmailClaim? email = identity.Claims.FindFirst<EmailClaim>();
EmailClaim? last = identity.Claims.FindLast<EmailClaim>();
IEnumerable<EmailClaim> all = identity.Claims.OfType<EmailClaim>();
```

`OfType<TClaim>()` yields claims that are already of `TClaim`, and also converts
raw claims whose claim type is registered for `TClaim`. Qowaiv's built-in claim
types are registered automatically.

## Custom claims

To make a custom claim convertible from a raw claim, decorate it with
`[ClaimType]` and provide a public constructor accepting a `Claim` (or a public
static `Convert(Claim)` method):

``` csharp
[ClaimType("role-code")]
public sealed class RoleCodeClaim(Claim claim) : Claim<int>(claim);
```

Custom claims without registration can still be used directly and are returned by
`OfType<TClaim>()` when the claim instance is already of that type.

## JSON claim values

`JsonClaimValueTypes` defines value type names for JSON payloads: `JSON`,
`JSON_ARRAY`, and `JSON_NULL`. On platforms with `System.Text.Json`, these are
deserialized automatically by the default conversion.
