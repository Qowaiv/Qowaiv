# Claims

[System.Security.Claims.Claim](https://learn.microsoft.com/dotnet/api/system.security.claims.claim)
is the preferred way of dealing with authentication and authorization within
.NET applications. Qowaiv adds typed claims, so the value is parsed once and
exposed as a strongly typed `Value`.

## Typed claims

Derive from `Qowaiv.Security.Claims.Claim<TValue>`. The raw claim value is
available as `Raw`; `Value` gives the converted value and `HasValue` indicates
whether conversion succeeded and the value is considered valid.

The default conversion of `TryConvert` depends on `TValue` and `ValueType`:

- If `TValue` is `string`, `Raw` is used directly.
- If `ValueType` is `JSON`, `JSON_ARRAY`, or `JSON_NULL` (on targets with
  `System.Text.Json`), the raw value is JSON-deserialized.
- Otherwise, a public static `bool TryParse(string, IFormatProvider, out TValue)`
  method (called with invariant culture) is tried first, followed by a
  `TypeConverter` that can convert from string.

The converted value is cached on first access and checked with `IsValid`, which
rejects values such as `Unknown`/empty. Override `TryConvert` to customize
conversion, and override `IsValid` to customize validity.

## Built-in claims

| Claim              | Value type      | Claim type(s)                             |
|--------------------|-----------------|-------------------------------------------|
| `CountryClaim`     | `Country`       | `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/country`, `country` |
| `DateOfBirthClaim` | `Date`          | `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/dateofbirth`, `birthdate` |
| `EmailClaim`       | `EmailAddress`  | `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress`, `email` |
| `LocalityClaim`    | `CultureInfo`   | `locale`                                  |
| `PostalCodeClaim`  | `PostalCode`    | `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/postalcode`, `postal_code` |

Claims that support multiple claim type strings take the claim type as their
first constructor argument:

``` csharp
var country = new CountryClaim("country", "NL");
var standard = new CountryClaim(ClaimTypes.Country, "NL");
```

Only the listed claim types are accepted (case-sensitive); any other type
throws `ArgumentOutOfRangeException`. Claims with a single claim type, such as
`LocalityClaim`, do not take a type argument.

## Querying claims

Use the LINQ extensions in `Qowaiv.Linq` on `IEnumerable<Claim>` to find and
convert claims:

``` csharp
ClaimsIdentity identity = ...;

EmailClaim? email = identity.Claims.FindFirst<EmailClaim>();
EmailClaim? last = identity.Claims.FindLast<EmailClaim>();
IEnumerable<EmailClaim> all = identity.Claims.OfType<EmailClaim>();
```

`OfType<TClaim>()` yields claims that are already of `TClaim`, and also converts
raw claims whose claim type is registered for `TClaim`. Built-in claim types are
registered up front; custom claims decorated with `[ClaimType]` are resolved on
first use.

## Custom claims

To make a custom claim convertible from a raw claim, decorate the claim class
itself with one or more `[ClaimType]` attributes and provide a public
constructor accepting a `Claim` (or a public static `Claim Convert(Claim)`
method):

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
