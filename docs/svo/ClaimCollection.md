# Claim Collection

`Qowaiv.Security.Claims.ClaimCollection` is an ordered, read-only collection of
claims. It implements `IReadOnlyList<Claim>` (and `ICollection<Claim>` with its
mutating members disabled), so claims can be indexed, enumerated, and queried
with LINQ.

## Order matters
The order in which claims are supplied is preserved, duplicates included. Null
claims are ignored. This makes operations such as `FindFirst` and `FindLast`
deterministic.

```csharp
ClaimCollection claims =
[
    new LocalityClaim("es-EC"),
    new EmailClaim("first@qowaiv.org"),
    new EmailClaim("last@qowaiv.org"),
];

claims.Count;                                 // 3
claims[0].Should().BeOfType<LocalityClaim>();
claims.FindFirst<EmailClaim>()!.Value;        // first@qowaiv.org
claims.FindLast<EmailClaim>()!.Value;         // last@qowaiv.org
```

## Typed conversion
By default, raw `System.Security.Claims.Claim` instances are converted by
`ClaimConverter.Global` while the collection is created. Claims that are
already typed are kept as-is.

```csharp
ClaimCollection claims = [new Claim("email", "info@qowaiv.org")];
claims.FindFirst<EmailClaim>()!.Value.Should().Be(EmailAddress.Parse("info@qowaiv.org"));
```

To use a different converter, pass it as the first element of a collection
expression with `with(...)`, or call `ClaimCollection.New` directly:

```csharp
var converter = new ClaimConverter().AddRange(typeof(MyCustomClaim));

ClaimCollection claims = [with(converter), new Claim("custom", "42")];
var same = ClaimCollection.New(converter, new Claim("custom", "42"));
```

## Immutable additions
`Add` and `AddRange` return a new collection; the original is never changed.

```csharp
var first = ClaimCollection.New(new EmailClaim("first@qowaiv.org"));
var second = first.Add(new EmailClaim("second@qowaiv.org"));

first.Count;  // 1
second.Count; // 2
```

## JSON claim value types
`JsonClaimValueTypes` defines the `ValueType` values used by the default JSON
conversion: `JSON`, `JSON_ARRAY`, and `JSON_NULL`.
