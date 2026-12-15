using FluentValidation;
using MathNet.Numerics.Random;
using Qowaiv;
using Qowaiv.Validation.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Specs.Validation.TestData.Small;

/// <summary>
/// A model similar to <see cref="Root"/>, but without any (potential)
/// circularity: all types are sealed, and none refers (indirectly) to itself.
/// </summary>
public sealed class NotCircularModel : IValidatableObject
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
    public Child[] Children { get; init; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (RequiredName.Any(char.IsLetter)) yield return ValidationMessage.Error("Only digits are allowed", nameof(RequiredName));
    }

    public sealed class Child : IValidatableObject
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

        public ChildDetail? Detail { get; init; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (JustIgnore1 + JustIgnore2 + JustIgnore3 > short.MaxValue) yield return ValidationMessage.Error("Too much");
        }
    }

    public sealed class ChildDetail
    {
        [Mandatory]
        public EmailAddress Email { get; init; } = EmailAddress.Parse("info@qowaiv.org");

        public int JustIgnore1 { get; init; }

        public int JustIgnore2 { get; init; }

        public int JustIgnore3 { get; init; }
    }
}

public sealed class NotCircularModelValidator : AbstractValidator<NotCircularModel>
{
    public NotCircularModelValidator()
    {
        RuleFor(m => m.RequiredName).Required().MinimumLength(6).Must(NoLetters);
        RuleForEach(m => m.Children).SetValidator(NotCircularChildValidator.Instance);
    }

    private static bool NoLetters(string name) => !name.Any(char.IsLetter);
}

public sealed class NotCircularChildValidator : Qowaiv.Validation.Fluent.ModelValidator<NotCircularModel.Child>
{
    public static readonly NotCircularChildValidator Instance = new();

    public NotCircularChildValidator()
    {
        RuleFor(m => m.Email).Required();
        RuleFor(m => m).Must(AddUp);
        RuleFor(m => m.Detail!.Email).Required().When(m => m.Detail is not null);
    }

    private static bool AddUp(NotCircularModel.Child child) => child.JustIgnore1 + child.JustIgnore2 + child.JustIgnore3 <= short.MaxValue;
}
