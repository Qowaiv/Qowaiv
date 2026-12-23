using System.Collections.Concurrent;
using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>
/// A registry that maps a typed <see cref="Claim"/> class to the claim type
/// strings it supports and a function that converts a non-generic
/// <see cref="Claim"/> into that typed claim.
/// </summary>
/// <remarks>
/// Built-in typed claims are pre-registered. Custom typed claims are resolved on
/// first use by decorating them with <see cref="ClaimTypeAttribute"/> and
/// providing a public constructor that accepts a <see cref="Claim"/> or a public
/// static <c>Claim Convert(Claim)</c> method.
/// </remarks>
[Mutable]
internal sealed class ClaimConverter : IReadOnlyCollection<Type>
{
    /// <summary>
    /// A global singleton instance of the <see cref="ClaimConverter"/>.
    /// </summary>
    public static ClaimConverter Global { get; } = new();

    [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
    private readonly ConcurrentDictionary<Type, ClaimInfo> Converters = new()
    {
        [typeof(CountryClaim)] /*.....*/ = new(CountryClaim.Convert, ClaimTypes.Country, "country"),
        [typeof(DateOfBirthClaim)] /*.*/ = new(DateOfBirthClaim.Convert, ClaimTypes.DateOfBirth, "birthdate"),
        [typeof(EmailClaim)] /*.......*/ = new(EmailClaim.Convert, ClaimTypes.Email, "email"),
        [typeof(LocalityClaim)] /*....*/ = new(LocalityClaim.Convert, "locale"),
        [typeof(PostalCodeClaim)] /*..*/ = new(PostalCodeClaim.Convert, ClaimTypes.PostalCode, "postal_code"),
    };

    /// <inheritdoc />
    public int Count => Converters.Count;

    [Impure]
    public ClaimInfo TryGet(Type type)
    {
        if (Converters.TryGetValue(type, out var info)) return info;
        if (ClaimInfo.Create(type) is { HasValue: true } result)
        {
            Converters[type] = result;
            return result;
        }
        return default;
    }

    /// <inheritdoc />
    [Pure]
    public IEnumerator<Type> GetEnumerator() => Converters.Keys.GetEnumerator();

    /// <inheritdoc />
    [Pure]
    [ExcludeFromCodeCoverage/* Justification = "Legacy non-generic interface." */]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
