using Qowaiv.Validation.DataAnnotations;
using Specs.DataAnnotations.Stubs;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using ValidationSeverity = Qowaiv.Validation.Abstractions.ValidationSeverity;

namespace Data_annotations.Validator_specs;

public class Validates_children_when_child_type
{
    [Test]
    public void is_IValidatableObject()
        => new WithIValidatableChild()
        .ValidateWith(new AnnotatedModelValidator<WithIValidatableChild>())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("Answer to the Ultimate Question of Life, the Universe, and Everything.", "Child.Answer"));
  
    [Test]
    public void Has_any_property_with_validation_attribute()
        => new WithChildWithAttributes()
        .ValidateWith(new AnnotatedModelValidator<WithChildWithAttributes>())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The Answer field is required.", "Child.Answer"));
  
    internal class WithIValidatableChild
    {
        public IValidatableChild Child { get; } = new();
    }
   
    internal class WithChildWithAttributes
    {
        public ChildWithAttributes Child { get; } = new();
    }

    internal class IValidatableChild : IValidatableObject
    {
        public int Answer { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Answer != 42) yield return ValidationMessage.Error("Answer to the Ultimate Question of Life, the Universe, and Everything.", nameof(Answer));
        }
    }

    internal class ChildWithAttributes
    {
        [Mandatory]
        public int? Answer { get; set; }
    }
}

public class Supports
{
    [Test]
    public void dependency_injection()
    {
        var model = new WithDI { Answer = 42 };
        var provider = new ServiceProviderStub
        {
            { typeof(AnswerService), new AnswerService(42) }
        };
        model.ValidateWith(new AnnotatedModelValidator<WithDI>(provider))
            .Should().BeValid();
    }

    [Test]
    public void empty_service_provider_by_default()
        => new WithDI().ValidateWith(new AnnotatedModelValidator<WithDI>()).Should().BeValid();

    [Test]
    public void fields()
    => new Model.With.Fields()
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Answer field is not allowed.", "Answer"));

    [Test]
    public void models_with_circularity()
    {
        var model = new WithLoop();
        model.Child.Parent = model;
        model.ValidateWith(new AnnotatedModelValidator<WithLoop>())
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The Answer field is required.", "Child.Answer"));
    }

    [Test]
    public void models_with_collections_of_children_to_validate()
    {
        var model = new WithChildren
        {
            Records = [new ChildRecord(null), new ChildRecord(null)],
        };
        model.ValidateWith(new AnnotatedModelValidator<WithChildren>())
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Value field is required.", "Records[0].Value"),
                ValidationMessage.Error("The Value field is required.", "Records[1].Value"));
    }

    [Test]
    public void models_with_not_annotated_arrays_that_would_throw()
    {
        var model = new Model.With.InaccessibleArray();
        model.ValidateWith(new AnnotatedModelValidator<Model.With.InaccessibleArray>())
            .Should().BeValid();
    }

    [Test]
    public void models_with_not_annotated_immutable_arrays_that_would_throw()
    {
        var model = new WithImmutableArray();
        model.ValidateWith(new AnnotatedModelValidator<WithImmutableArray>())
            .Should().BeValid();
    }

    [Test]
    public void models_with_not_annotated_array_segments_that_would_throw()
    {
        var model = new WithArraySegment();
        model.ValidateWith(new AnnotatedModelValidator<WithArraySegment>())
            .Should().BeValid();
    }

    [Test]
    public void models_with_initialized_empty_immutable_arrays()
        => new WithImmutableItems { Items = [] }
        .ValidateWith(new AnnotatedModelValidator<WithImmutableItems>())
        .Should().BeValid();

    [Test]
    public void models_with_nullable_immutable_arrays_without_value()
        => new WithNullableImmutableItems()
        .ValidateWith(new AnnotatedModelValidator<WithNullableImmutableItems>())
        .Should().BeValid();

    [Test]
    [Culture("en-US")]
    public void models_with_nullable_immutable_arrays_with_a_value()
        => new WithNullableImmutableItems { Items = ImmutableArray.Create(new Item(null)) }
        .ValidateWith(new AnnotatedModelValidator<WithNullableImmutableItems>())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The Value field is required.", "Items[0].Value"));

    [Test]
    [Arguments(ValidationSeverity.Info)]
    [Arguments(ValidationSeverity.Warning)]
    [Arguments(ValidationSeverity.Error)]
    public void all_severity_levels(ValidationSeverity severity)
    {
        var model = new WithSeverity(severity);
        var validator = new AnnotatedModelValidator<WithSeverity>();
        var result = validator.Validate(model).Messages.Single();
        result.Severity.Should().Be(severity);
        result.Message.Should().Be("Has custom severity.");
    }

    [Test]
    public void severity_none_as_no_validation_result()
        => new WithSeverity(ValidationSeverity.None)
        .ValidateWith(new AnnotatedModelValidator<WithSeverity>())
        .Should().BeValid()
        .WithoutMessages();

    internal class WithDI : IValidatableObject
    {
        public int? Answer { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var service = validationContext.GetService<AnswerService>();
            if (Answer != service?.Answer) yield return ValidationMessage.Error("Wrong answer!", nameof(Answer));
        }
    }

    internal class WithLoop
    {
        public ChildWithLoop Child { get; } = new();
    }
    internal class ChildWithLoop
    {
        public WithLoop? Parent { get; set; }
        
        [Mandatory]
        public int? Answer { get; set; }
    }

    internal class WithChildren
    {
        public ChildRecord[]? Records { get; set; }
    }

    internal class WithImmutableArray
    {
        public ImmutableArray<string> Items { get; init; }
    }

    internal class WithArraySegment
    {
        public ArraySegment<string> Items { get; init; }
    }

    internal sealed record ChildRecord([property: Mandatory]int? Value);

    internal sealed record AnswerService(int Answer);

    internal record WithSeverity(ValidationSeverity Severity) : IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            yield return (ValidationMessage)ValidationMessage.For(Severity, "Has custom severity.")!;
        }
    }
}

/// <remarks>
/// The default values of <see cref="ImmutableArray{T}"/> and <see cref="ArraySegment{T}"/>
/// are not initialized: they can not be enumerated (they throw), and so not be validated.
/// </remarks>
public class Reports_not_initialized
{
    [Test]
    [Culture("en-US")]
    public void immutable_arrays_of_annotated_items()
        => new WithImmutableItems()
        .ValidateWith(new AnnotatedModelValidator<WithImmutableItems>())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The Items field has not been initialized.", "Items"));

    [Test]
    [Culture("en-US")]
    public void array_segments_of_annotated_items()
        => new WithArraySegmentItems()
        .ValidateWith(new AnnotatedModelValidator<WithArraySegmentItems>())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The Items field has not been initialized.", "Items"));

    [Test]
    [Culture("en-US")]
    public void immutable_arrays_decorated_with_validation_attributes()
        => new WithDecoratedImmutableArray()
        .ValidateWith(new AnnotatedModelValidator<WithDecoratedImmutableArray>())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The Items field has not been initialized.", "Items"));

    [Test]
    [Culture("en-US")]
    public void nullable_immutable_arrays_with_a_not_initialized_value()
        => new WithNullableImmutableItems { Items = default(ImmutableArray<Item>) }
        .ValidateWith(new AnnotatedModelValidator<WithNullableImmutableItems>())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The Items field has not been initialized.", "Items"));

    [Test]
    [Arguments("en-US", "The Items field has not been initialized.")]
    [Arguments("en-GB", "The Items field has not been initialised.")]
    [Arguments("nl-NL", "Het veld Items is niet geïnitialiseerd.")]
    public void culture_dependent(CultureInfo culture, string message)
    {
        using var _ = culture.Scoped();
        new WithImmutableItems()
            .ValidateWith(new AnnotatedModelValidator<WithImmutableItems>())
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error(message, "Items"));
    }
}

file sealed class WithImmutableItems
{
    public ImmutableArray<Item> Items { get; init; }
}

file sealed class WithNullableImmutableItems
{
#pragma warning disable QW0008 // Define the property as not-nullable as its type has a defined empty state.
    // This is part of the test.
    public ImmutableArray<Item>? Items { get; init; }
#pragma warning restore QW0008 // Define the property as not-nullable as its type has a defined empty state.
}

file sealed class WithArraySegmentItems
{
    public ArraySegment<Item> Items { get; init; }
}

file sealed class WithDecoratedImmutableArray
{
    [Any]
    public ImmutableArray<string> Items { get; init; }
}

file sealed record Item([property: Mandatory] int? Value);
