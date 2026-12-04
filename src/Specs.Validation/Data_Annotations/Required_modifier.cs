using Qowaiv.Validation.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace Specs.DataAnnotations;

public class Required_modifier
{
    [Test]
    public void makes_non_nullable_references_types_required()
    {
        var model = new RequiredModel
        {
            Nullable = "Some text",
            NotNullable = null!,
            Svo = EmailAddress.Parse("info@qowaiv.org"),
        };

        var validator = new AnnotatedModelValidator<RequiredModel>();

        validator.Validate(model)
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The NotNullable field is required.", "NotNullable"));
    }

    [Test]
    public void allows_string_empty()
    {
        var model = new RequiredModel
        {
            Nullable = "Some text",
            NotNullable = "",
            Svo = EmailAddress.Parse("info@qowaiv.org"),
        };

        var validator = new AnnotatedModelValidator<RequiredModel>();

        validator.Validate(model)
            .Should().BeValid()
            .WithoutMessages();
    }

    [Test]
    public void has_lower_priority_than_attributes()
    {
        var model = new DecoratedModel { NotNullable = string.Empty };

        var validator = new AnnotatedModelValidator<DecoratedModel>();

        validator.Validate(model)
            .Should().BeValid()
            .WithMessages();
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    public void does_not_alter_nullable_references_types(string? value)
    {
        var model = new RequiredModel
        {
            Nullable = value,
            NotNullable ="Some value",
            Svo = EmailAddress.Parse("info@qowaiv.org"),
        };

        var validator = new AnnotatedModelValidator<RequiredModel>();

        validator.Validate(model)
            .Should().BeValid()
            .WithMessages();
    }

    [Test]
    public void does_not_alter_reference_types()
    {
        var model = new RequiredModel
        {
            Nullable = null,
            NotNullable = "Some value",
            Svo = EmailAddress.Empty,
        };

        var validator = new AnnotatedModelValidator<RequiredModel>();

        validator.Validate(model)
            .Should().BeValid()
            .WithMessages();
    }

    [Test]
    public void makes_non_nullable_references_types_required_when_most_members_are_nullable()
    {
        var model = new MostlyNullableModel { Property = null!, Field = null! };

        var validator = new AnnotatedModelValidator<MostlyNullableModel>();

        validator.Validate(model)
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Property field is required.", "Property"),
                ValidationMessage.Error("The Field field is required.", "Field"));
    }

    [Test]
    public void makes_non_nullable_references_types_with_nullable_type_arguments_required()
    {
        var model = new WithNullableTypeArgumentModel { Items = null! };

        var validator = new AnnotatedModelValidator<WithNullableTypeArgumentModel>();

        validator.Validate(model)
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The Items field is required.", "Items"));
    }

    [Test]
    public void makes_nullable_oblivious_references_types_required()
    {
        var model = new ObliviousModel { NotAnnotated = null };

        var validator = new AnnotatedModelValidator<ObliviousModel>();

        validator.Validate(model)
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The NotAnnotated field is required.", "NotAnnotated"));
    }

    [Test]
    public void does_not_alter_nullable_value_types()
    {
        var model = new NullableValueTypeModel { Number = null };

        var validator = new AnnotatedModelValidator<NullableValueTypeModel>();

        validator.Validate(model)
            .Should().BeValid()
            .WithoutMessages();
    }

    internal class RequiredModel
    {
        public required string? Nullable { get; init; }

        [Length.AtLeast(2)]
        public required string NotNullable { get; init; }

        public required EmailAddress Svo { get; init; }
    }

    /// <remarks>
    /// As most members are nullable, the compiler decorates the type with
    /// [NullableContext(2)], and the non-nullable members with [Nullable(1)].
    /// </remarks>
    internal class MostlyNullableModel
    {
        public string? First { get; init; }

        public string? Second { get; init; }

        public string? Third { get; init; }

        public string? Fourth { get; init; }

        public string? Fifth { get; init; }

        public required string Property { get; init; }

#pragma warning disable S1104 // Fields should not have public accessibility
        // This is part of the test.
        public required string Field;
#pragma warning restore S1104 // Fields should not have public accessibility
    }

    /// <remarks>
    /// The compiler decorates the property with [Nullable(1, 2)].
    /// </remarks>
    internal class WithNullableTypeArgumentModel
    {
        public required List<string?> Items { get; init; }
    }

#nullable disable
    internal class ObliviousModel
    {
        public required string NotAnnotated { get; init; }
    }
#nullable restore

    internal class NullableValueTypeModel
    {
        public required int? Number { get; init; }
    }

    internal class DecoratedModel
    {
        [Length.AtLeast(2)]
        [Required(AllowEmptyStrings = true)]
        public required string NotNullable { get; init; }
    }
}
