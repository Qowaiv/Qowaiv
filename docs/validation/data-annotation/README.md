# Qowaiv DataAnnotations based validation
Provides a data annotations based implementation of the [`Qowaiv.Validation.Abstractions.IValidator<TModel>`](../Validator.md)
and data annotation attributes. The attributes have [a page of their own](Attributes.md).

## Annotated model validator
The `AnnotatedModelValidator<TModel>` validates a model using its data annotations. It returns a
[`Result<TModel>`](../Result.md) of the validated model:

```csharp
var validator = new AnnotatedModelValidator<Order>();
Result<Order> result = validator.Validate(order);

foreach (var message in result.Messages)
{
    Console.WriteLine($"{message.PropertyName}: {message.Message}");
}
```

`AnnotatedModelValidator.Validate(order)` does the same without an instance. A service provider and a
dictionary of items, for the `ValidationContext` of the attributes, can be passed to the constructor.
Reading `Value` of an invalid result throws an [`InvalidModel`](../InvalidModel.md) exception.

## Nested models and collections
The validator also validates the models that a model refers to, and the items of its collections. A
message's property name is the path to the property:

```csharp
public sealed class Order
{
    [Required]
    public required string Customer { get; init; }

    [Any]
    public required List<OrderLine> Lines { get; init; }

    public Address? Delivery { get; init; }
}

public sealed class OrderLine
{
    [Required]
    public required string Product { get; init; }

    [Positive]
    public int Quantity { get; init; }
}

public sealed class Address
{
    [Required]
    public required string Street { get; init; }

    [Mandatory]
    public HouseNumber HouseNumber { get; init; }
}
```

An order with an empty second line and an empty address gives:

| Property name          | Message                                           |
|:-----------------------|:--------------------------------------------------|
| `Lines[1].Product`     | The Product field is required.                    |
| `Lines[1].Quantity`    | The value of the Quantity field must be positive. |
| `Delivery.Street`      | The Street field is required.                     |
| `Delivery.HouseNumber` | The HouseNumber field is required.                |

A model that implements `IValidatableObject` is also validated by its `Validate` method.

## Performance
In BenchmarkDotNet runs, `AnnotatedModelValidator` validates 2–8× faster than
MiniValidation and 1.2–4.3× faster than FluentValidation, and allocates about a
quarter of what MiniValidation does. See the
[Qowaiv.Validation.DataAnnotations vs MiniValidation vs FluentValidation performance benchmark](../../benchmarks/DataAnnotations.md)
for the results and how to reproduce them.

## Validation messages
`Qowaiv.Validation.DataAnnotations.ValidationMessage` inherits Microsoft's
`ValidationResult`, and implements `Qowaiv.Validation.Abstractions.IValidationMessage`.
This allows the creation of messages with different severities:

```csharp
var none = ValidationMessage.None; // returns null; use ValidationMessage.None to express the intent.
var info = ValidationMessage.Info(message, args);
var warn = ValidationMessage.Warn(message, args);
var error = ValidationMessage.Error(message, args);
```

Only an error makes a result invalid: a model whose `Validate` method returns a warning is still
valid. `Qowaiv.Validation.Abstractions` has a [`ValidationMessage`](../ValidationMessage.md) of its
own; with both namespaces in scope, the name needs its namespace.

## Required modifier
The [`required`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/required) modifier is available since C# 11.
When a model has a property with a `required` modifier, it is considered being
decorated with a `[Required]` attribute via the `required` modifier when the
property:
1. is a reference type
2. lacks a nullable (`?`) annotation

So in this example:

```csharp
public class Model
{
    public required string RequiredByModifier { get; init; }

    public required string? Optional { get; init; }

    [Required(AllowEmptyStrings = true)]
    public required string AllowStringEmpty { get; init; }
}
```

The first property is considered required by the `AnnotatedModelValidator`, and
the second one is considered optional. The third one is also considered required,
but via the attribute it was decorated with, not because of the `required` modifier.
