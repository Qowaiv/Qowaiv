namespace Qowaiv.Validation.DataAnnotations;

[Flags]
internal enum AnnotationChecks
{
    None = 0,

    /// <summary>Type contains members.</summary>
    Members /*.....*/ = 0b00000001,

    /// <summary>Type is enumerable (and its items have annotations).</summary>
    Enumerable /*..*/ = 0b00000010,

    /// <summary>Type implements <see cref="IValidatableObject"/>.</summary>
    Validatable /*.*/ = 0b00000100,

    /// <summary>Type is not sealed.</summary>
    Inheritance /*.*/ = 0b00001000,

    /// <summary>Indicates that a member value can safely be accessed without the change of crashing.</summary>
    IsSafe /*......*/ = 0b00010000,

    /// <summary>Type is sealed concreated class or struct.</summary>
    FixedType /*...*/ = 0b00100000,

    /// <summary>Type (or the value of a member) can not contain a circular structure.</summary>
    NotCircular /*.*/ = 0b01000000,

    /// <summary>Member value has to be initialized, as the default of its type (e.g. <c>ImmutableArray&lt;T&gt;</c>) can not be used.</summary>
    Initialized /*.*/ = 0b10000000,

    /// <summary>When a type is not sealed, it can result in anything.</summary>
    NotSealed = Inheritance | Members | Enumerable,

    /// <summary>Recursion should be applied if any of the flags is checked.</summary>
    Recursive = Members | Enumerable | Validatable,
}

internal static class AnnotationCheck
{
    /// <summary>Gets the checks to apply on the type, based on the type itself.</summary>
    /// <remarks>
    /// Whether the items of a sealed enumerable type have to be validated is
    /// decided by the <see cref="AnnotationStore"/>, as it deals with cycles.
    /// Nullable value types do not get here, as the store resolves them as
    /// their underlying type.
    /// </remarks>
    [Pure]
    public static AnnotationChecks New(Type type) => type switch
    {
        { IsSealed: false, ImplementsIValidatableObject: true } => AnnotationChecks.NotSealed | AnnotationChecks.Validatable,
        { IsSealed: false } => AnnotationChecks.NotSealed,
        { ImplementsIValidatableObject: true } => AnnotationChecks.Validatable,
        _ => AnnotationChecks.None,
    };
}
