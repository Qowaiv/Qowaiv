using FluentValidation;
using MathNet.Numerics.Random;
using Qowaiv;
using Qowaiv.Validation.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Specs.Validation.TestData.Small;

public sealed class SmallModel : IValidatableObject
{
    [Length.AtLeast(6)]
    [Required]
    public string RequiredName { get; init; } = "123456";

    [Optional]
    public string? OptionalName { get; init; }

    public int JustIgnore1 { get; init; }

    public int JustIgnore2 { get; init; }

    public int JustIgnore3 { get; init; }

    [Any]
    public List<Child> Children { get; init; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (RequiredName.Any(char.IsLetter)) yield return ValidationMessage.Error("Only digits are allowed", nameof(RequiredName));
    }

    public class Child : IValidatableObject
    {
        [Mandatory]
        public EmailAddress Email { get; init; } = EmailAddress.Parse("info@qowaiv.org");

#pragma warning disable QW0101 // Required attribute cannot invalidate value types
        // This is part of the test
        [Required]
#pragma warning restore QW0101 // Required attribute cannot invalidate value types
        public bool UseLessAnntation { get; init; }

        public int JustIgnore1 { get; init; }

        public int JustIgnore2 { get; init; }

        public int JustIgnore3 { get; init; }

        public Child? SomeChild { get; init; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (JustIgnore1 + JustIgnore2 + JustIgnore3 > short.MaxValue) yield return ValidationMessage.Error("Too much");
        }
    }
}

public sealed class SmallModelValidator : AbstractValidator<SmallModel>
{
    public SmallModelValidator()
    {
        RuleFor(m => m.RequiredName).Required().MinimumLength(6).Must(NoLetters);
        RuleForEach(m => m.Children).SetValidator(ChildValdator.Instance);
    }

    private static bool NoLetters(string name) => !name.Any(char.IsLetter);
}

public sealed class ChildValdator : Qowaiv.Validation.Fluent.ModelValidator<SmallModel.Child>
{
    public static readonly ChildValdator Instance = new();
    public ChildValdator()
    {
        RuleFor(m => m.Email).Required();
        RuleFor(m => m).Must(AddUp);
#pragma warning disable CS8620 // Nullabillity does not matter here.
        RuleFor(m => m.SomeChild).SetValidator(this);
#pragma warning restore CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
    }

    private static bool AddUp(SmallModel.Child child) => child.JustIgnore1 + child.JustIgnore2 + child.JustIgnore3 <= short.MaxValue;
}
