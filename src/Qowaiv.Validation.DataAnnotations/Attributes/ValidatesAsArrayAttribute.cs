namespace Qowaiv.Validation.DataAnnotations;

/// <summary>
/// Decorates a member to be treated as an (sealed) array, instead of a type
/// that can only be determined at runtime.
/// </summary>
/// <remarks>
/// This (potentially) avoids circular-dependency tracking for collection
/// members declared as not sealed like <see cref="List{T}"/> or <see cref="ICollection{T}"/>.
/// </remarks>
[AttributeUsage(AttributeTarget.Member, AllowMultiple = false)]
public sealed class ValidatesAsArrayAttribute : Attribute;
