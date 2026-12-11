using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Decorates a typed <see cref="Claim"/> to link it to a claim type.</summary>
/// <param name="type">
/// The claim type string to register the decorated claim for.
/// </param>
/// <remarks>
/// Apply the attribute multiple times to register a claim for multiple type
/// strings. The decorated type must have a public constructor accepting a
/// <see cref="Claim"/> to be discovered by <see cref="ClaimConverter"/>.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ClaimTypeAttribute(string type) : Attribute
{
    /// <summary>The claim type this attribute registers.</summary>
    public string Type { get; init; } = type;
}
