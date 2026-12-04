# Strongly typed IDs
When identifiers are bare `Guid`s or `long`s, nothing stops a customer ID from
being passed where an order ID is expected. The
[Qowaiv.CodeGeneration.SingleValueObjects](https://www.nuget.org/packages/Qowaiv.CodeGeneration.SingleValueObjects/)
package generates a struct per identifier, so the compiler tells them apart.
Decorate a `readonly partial struct` with `[Id<TBehavior, TValue>]`, where
`TValue` is the type of the underlying value, and `TBehavior` the behavior that
handles it:

```csharp
[Id<GuidBehavior, Guid>]
public readonly partial struct CustomerId { }

[Id<Int64IdBehavior, long>]
public readonly partial struct OrderId { }
```

## Behaviors
The package has a behavior for each type of underlying value it supports:

| Behavior           | Value    | `Next()` returns               |
|--------------------|----------|--------------------------------|
| `GuidBehavior`     | `Guid`   | `Guid.NewGuid()`               |
| `UuidBehavior`     | `Uuid`   | `Uuid.Next()`                  |
| `Int32IdBehavior`  | `int`    | throws `NotSupportedException` |
| `Int64IdBehavior`  | `long`   | throws `NotSupportedException` |
| `StringIdBehavior` | `string` | a new `Uuid`, as string        |

`int` and `long` IDs accept zero and up; zero is the empty ID. A `Guid` ID
parses both the GUID notation and the shorter `Uuid` notation.

## What an ID offers
```csharp
var id = CustomerId.Parse("8a1a8c42-d2ff-e254-e26e-b6abcbf19420");
var guid = (Guid)id;                 // the underlying value
var same = CustomerId.Create(guid);  // equal to id
var next = CustomerId.Next();        // a new ID
var none = CustomerId.Empty;         // none.HasValue is false
```

Every generated ID has:
* `Empty` and `HasValue`; `default` is the empty ID.
* `Next()`, which asks the behavior for a new ID.
* `Parse()`, and `TryParse()` that returns either `null` for input it rejects,
  or a `bool` with the ID as `out` parameter.
* `Create()` and `TryCreate()` from the underlying value, and an explicit cast
  back to it. A `string` ID has neither: `Parse()` and `ToString()` do that.
* `ToByteArray()` and `FromBytes()`.
* Equality, comparison, formatting, a type converter, and JSON and XML
  serialization.

In JSON, an ID is written as a string, also when its underlying value is a
number. Reading takes a string or a number:

```csharp
var order = new Order(OrderId.Create(17), CustomerId.Parse("8a1a8c42-d2ff-e254-e26e-b6abcbf19420"));
var json = JsonSerializer.Serialize(order);
// {"Id":"17","Customer":"8a1a8c42-d2ff-e254-e26e-b6abcbf19420"}

public sealed record Order(OrderId Id, CustomerId Customer);
```

## Customization
To change how an ID behaves, inherit from one of the behaviors, and override
what should be different. A nested behavior stays private to the ID:

```csharp
[Id<Behavior, string>]
public readonly partial struct ProjectId
{
    private sealed class Behavior : StringIdBehavior
    {
        public override string NextId()
            => $"{Clock.Today().Year}-{Uuid.NewUuid().ToString()[..8]}";
    }
}
```

`ProjectId.Next()` now returns the year, a dash, and the first eight characters
of a new `Uuid`.

| To change                        | Override                                                  |
|----------------------------------|-----------------------------------------------------------|
| New IDs                          | `NextId()`                                                |
| Parsing                          | `TryTransform(string?, IFormatProvider?, out TValue?)`    |
| Which values are accepted        | `TryTransform(TValue, out TValue?)`, not for `string` IDs |
| Formatting                       | `ToString(TValue, string?, IFormatProvider?)`             |
| Sorting                          | `Compare(TValue?, TValue?)`                               |
| JSON and XML                     | `ToJson(TValue)` and `ToXml(TValue)`                      |
| The message for unparsable input | `InvalidFormatMessage(string?, IFormatProvider?)`         |
| Bytes                            | `ToByteArray(TValue)` and `FromBytes(byte[])`             |
| Type conversion                  | `CanConvertFrom()`, `CanConvertTo()` and `ConvertTo()`    |

JSON is read back through `Parse()`, so what `ToJson()` writes must parse.

For single value objects other than IDs, see
[Custom Single Value Object](CustomSingleValueObject.md).
