namespace Qowaiv.Validation.DataAnnotations;

[DebuggerDisplay("Checks = {Checks}, Members = {Members.Length}")]
internal sealed class TypeAnnotations(AnnotationChecks checks, MemberAnnotations[] members) : Annotations(checks)
{
    /// <summary>A sealed enumerable type, which lacks members and does not implement <see cref="IValidatableObject"/>.</summary>
    /// <remarks>
    /// Typically used for <see cref="Array"/>.
    /// </remarks>
    public static readonly TypeAnnotations SealedCollection = new(AnnotationChecks.Enumerable, []);

    /// <summary>A <see cref="SealedCollection"/> of which the items can not contain a circular structure.</summary>
    public static readonly TypeAnnotations NotCircularCollection = new(AnnotationChecks.Enumerable | AnnotationChecks.NotCircular, []);

    public readonly MemberAnnotations[] Members = members;

    /// <summary>
    /// Gets a value indicating whether a <see cref="ValidationContext"/> is needed
    /// for this type: when it implements <see cref="IValidatableObject"/>, or when
    /// any of its members has an attribute that requires the context.
    /// </summary>
    [Pure]
    public bool NeedsContext { get; }
        = (checks & AnnotationChecks.Validatable) != AnnotationChecks.None
        || members.Any(m => m.RequiresContext);

    /// <summary>Gets the <see cref="TypeAnnotations"/> of the <see cref="Type"/>.</summary>
    /// <param name="type">
    /// The type to get the annotations from.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// When the type is <see langword="null" />.
    /// </exception>
    /// <returns>
    /// The annotations of the type or <see langword="null" /> if the type lacks annotations.
    /// </returns>
    [Pure]
    internal static TypeAnnotations? Get(Type type)
        => Store.Get(Guard.NotNull(type));

    /// <summary>Gets the <see cref="TypeAnnotations"/> that apply to all items of the enumerable <see cref="Type"/>.</summary>
    /// <param name="type">
    /// The enumerable type to get the annotations of its items from.
    /// </param>
    /// <returns>
    /// The annotations of the items, or <see langword="null" /> if the items lack annotations,
    /// or have to be resolved per item.
    /// </returns>
    [Pure]
    internal static TypeAnnotations? GetItems(Type type)
        => Store.GetItems(Guard.NotNull(type));

    private static readonly AnnotationStore Store = new();
}
