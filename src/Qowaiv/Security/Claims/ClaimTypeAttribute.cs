using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Decorates a typed <see cref="Claim"/> to link it to a claim type.</summary>
/// <param name="type">
/// The claim type string to register the decorated claim for.
/// </param>
/// <remarks>
/// Apply the attribute multiple times to register a claim for multiple type
/// strings. To be discovered by <see cref="ClaimConverter"/>, the decorated
/// type must provide a public constructor accepting a <see cref="Claim"/> or
/// a public static <c>Claim Convert(Claim)</c> method.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ClaimTypeAttribute(string type) : Attribute
{
    /// <summary>The claim type this attribute registers.</summary>
    public string Type { get; } = type;
}
