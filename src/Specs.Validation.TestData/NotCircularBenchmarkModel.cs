using FluentValidation;
using MathNet.Numerics.Random;
using Qowaiv.Validation.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Qowaiv.Validation.TestData;

/// <summary>
/// A model similar to <see cref="BenchmarkModel"/>, but without any (potential)
/// circularity: all types are sealed, and none refers (indirectly) to itself.
/// </summary>
public sealed class NotCircularBenchmarkModel : IValidatableObject
{
    public static NotCircularBenchmarkModel New(int count)
    {
        var rnd = new MersenneTwister(count);

        var children = new Child[count];

        for (var i = 0; i < count; i++)
        {
            children[i] = new Child
            {
                JustIgnore1 = rnd.Next(0, 100),
                JustIgnore2 = rnd.Next(0, 100),
                JustIgnore3 = rnd.Next(0, 100),
                UseLessAnntation = rnd.NextDouble() > 0.6,
                Detail = new()
                {
                    JustIgnore1 = rnd.Next(0, 100),
                    JustIgnore2 = rnd.Next(0, 100),
                    JustIgnore3 = rnd.Next(0, 100),
                },
            };
        }
        return new()
        {
            JustIgnore1 = rnd.Next(),
            JustIgnore2 = rnd.Next(),
            JustIgnore3 = rnd.Next(),
            Children = children,
        };
    }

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

public sealed class NotCircularBenchmarkModelValidator : AbstractValidator<NotCircularBenchmarkModel>
{
    public NotCircularBenchmarkModelValidator()
    {
        RuleFor(m => m.RequiredName).Required().MinimumLength(6).Must(NoLetters);
        RuleForEach(m => m.Children).SetValidator(NotCircularChildValidator.Instance);
    }

    private static bool NoLetters(string name) => !name.Any(char.IsLetter);
}

public sealed class NotCircularChildValidator : Fluent.ModelValidator<NotCircularBenchmarkModel.Child>
{
    public static readonly NotCircularChildValidator Instance = new();

    public NotCircularChildValidator()
    {
        RuleFor(m => m.Email).Required();
        RuleFor(m => m).Must(AddUp);
        RuleFor(m => m.Detail!.Email).Required().When(m => m.Detail is not null);
    }

    private static bool AddUp(NotCircularBenchmarkModel.Child child) => child.JustIgnore1 + child.JustIgnore2 + child.JustIgnore3 <= short.MaxValue;
}
