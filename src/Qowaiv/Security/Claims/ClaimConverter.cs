using System.Collections.Concurrent;
using System.Reflection;
using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>
/// A converter that maps a claim type to a function that converts a non-generic
/// <see cref="Claim"/> into a typed one.
/// </summary>
/// <remarks>
/// Each claim type maps to a single converter. Typed claims are registered by
/// decorating them with <see cref="ClaimTypeAttribute"/> and providing a public
/// constructor that accepts a <see cref="Claim"/>. When multiple typed claims
/// claim the same type, define a dedicated <see cref="ClaimConverter"/> instead
/// of relying on discovery order.
/// </remarks>
[Mutable]
internal sealed class ClaimConverter : IReadOnlyCollection<Type>
{
    /// <summary>
    /// A global singleton instance of the <see cref="ClaimConverter"/>,
    /// initialized with all built-in typed claims and supplemented with typed
    /// claims found in the assemblies that are loaded on first access (except
    /// <c>Qowaiv</c>, <c>System.*</c>, and <c>Microsoft.*</c>).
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
    public ClaimInfo TryAdd(Type type, out bool added)
    {
        added = false;
        if (Converters.TryGetValue(type, out var info)) return info;
        if (ClaimInfo.Create(type) is { HasValue: true } result)
        {
            Converters[type] = result;
            added = true;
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
