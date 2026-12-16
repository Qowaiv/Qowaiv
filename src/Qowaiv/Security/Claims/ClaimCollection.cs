using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>
/// Represents an ordered, read-only collection of (potentially) strongly typed
/// claims.
/// </summary>
/// <remarks>
/// The order in which claims are supplied is preserved, including duplicates.
/// Null claims are ignored. A <see cref="ClaimConverter"/> can be supplied in a
/// collection expression with <c>with(converter)</c> as its first element:
/// <c>ClaimCollection claims = [with(myConverter), claim1, claim2];</c>.
/// </remarks>
[CollectionBuilder(typeof(ClaimCollection), nameof(New))]
[DebuggerDisplay("Count = {Count}")]
public readonly struct ClaimCollection : ICollection<Claim>, IReadOnlyList<Claim>
{
    private ClaimCollection(Claim[] items) => Items = items;

    [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
    private Claim[] Items => field ?? [];

    /// <summary>Gets the claim at the specified index.</summary>
    /// <param name="index">The zero-based index of the claim to get.</param>
    /// <exception cref="IndexOutOfRangeException">
    /// <paramref name="index"/> is outside the bounds of the collection.
    /// </exception>
    public Claim this[int index] => Items[index];

    /// <summary>Gets the number of claims in the collection.</summary>
    public int Count => Items.Length;

    /// <inheritdoc />
    bool ICollection<Claim>.IsReadOnly => true;

    /// <summary>
    /// Returns a copy of the claims collection with the specified claim added
    /// to the end.
    /// </summary>
    /// <param name="claim">
    /// The claim to add.
    /// </param>
    /// <returns>
    /// A new collection with the claim appended, or this collection when
    /// <paramref name="claim"/> is null.
    /// </returns>
    /// <remarks>
    /// This collection is not modified.
    /// </remarks>
    [Pure]
    public ClaimCollection Add(Claim? claim)
        => claim is null
            ? this
            : new([.. Items, ClaimConverter.Global.Convert(claim)]);

    /// <summary>
    /// Returns a copy of the claims collection with the specified claims added
    /// to the end.
    /// </summary>
    /// <param name="claims">
    /// The claims to add.
    /// </param>
    /// <returns>
    /// A new collection with the claims appended, or this collection when
    /// <paramref name="claims"/> is null.
    /// </returns>
    /// <remarks>
    /// Null claims are ignored; this collection is not modified.
    /// </remarks>
    [Pure]
    public ClaimCollection AddRange(params IEnumerable<Claim?> claims)
        => claims is null
            ? this
            : new([.. Items, ..Enumerable.OfType<Claim>(claims).Select(ClaimConverter.Global.Convert)]);

    /// <inheritdoc />
    [Pure]
    public bool Contains(Claim item) => Items.Contains(item);

    /// <inheritdoc />
    public void CopyTo(Claim[] array, int arrayIndex) => Items.CopyTo(array, arrayIndex);

    /// <summary>Tries to find the first claim of the specified type.</summary>
    /// <typeparam name="TClaim">
    /// The claim type.
    /// </typeparam>
    /// <returns>
    /// The first matching claim, or null when no claim of that type exists.
    /// </returns>
    [Pure]
    [OverloadResolutionPriority(16)]
    public TClaim? FindFirst<TClaim>() where TClaim : Claim
    {
        for (var i = 0; i < Items.Length; i++)
            if (Items[i] is TClaim claim) return claim;
        return null;
    }

    /// <summary>Tries to find the last claim of the specified type.</summary>
    /// <typeparam name="TClaim">
    /// The claim type.
    /// </typeparam>
    /// <returns>
    /// The last matching claim, or null when no claim of that type exists.
    /// </returns>
    [Pure]
    [OverloadResolutionPriority(16)]
    public TClaim? FindLast<TClaim>() where TClaim : Claim
    {
        for (var i = Items.Length - 1; i >= 0; i--)
            if (Items[i] is TClaim claim) return claim;
        return null;
    }

    /// <summary>Contains the claims of the specified type.</summary>
    /// <typeparam name="TClaim">
    /// The claim type.
    /// </typeparam>
    [Pure]
    [OverloadResolutionPriority(16)]
    public IEnumerable<TClaim> OfType<TClaim>() where TClaim : Claim
        => Enumerable.OfType<TClaim>(Items);

    /// <inheritdoc />
    [Pure]
    public IEnumerator<Claim> GetEnumerator() => Items.AsEnumerable().GetEnumerator();

    /// <inheritdoc />
    [Pure]
    [ExcludeFromCodeCoverage/* Justification = "Legacy non-generic interface." */]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <inheritdoc />
    [DoesNotReturn]
    void ICollection<Claim>.Add(Claim item) => throw new NotSupportedException();

    /// <inheritdoc />
    [DoesNotReturn]
    void ICollection<Claim>.Clear() => throw new NotSupportedException();

    /// <inheritdoc />
    [DoesNotReturn]
    bool ICollection<Claim>.Remove(Claim item) => throw new NotSupportedException();

    /// <summary>Creates a new collection of claims using <see cref="ClaimConverter.Global"/>.</summary>
    /// <param name="claims">
    /// The claims to add, in the order they should be kept.
    /// </param>
    [Pure]
    public static ClaimCollection New(params ReadOnlySpan<Claim?> claims) => New(null, claims);

    /// <summary>Creates a new collection of claims.</summary>
    /// <param name="converter">
    /// The converter used to convert claims to typed claims. When null,
    /// <see cref="ClaimConverter.Global"/> is used.
    /// </param>
    /// <param name="claims">
    /// The claims to add, in the order they should be kept.
    /// </param>
    /// <remarks>
    /// Null claims are ignored. This overload backs the collection expression
    /// <c>[with(converter), claim1, claim2]</c>.
    /// </remarks>
    [Pure]
    public static ClaimCollection New(ClaimConverter? converter, params ReadOnlySpan<Claim?> claims)
    {
        converter ??= ClaimConverter.Global;
        var builder = new List<Claim>(claims.Length);

        foreach (var claim in claims)
        {
            if (claim is { }) builder.Add(converter.Convert(claim));
        }

        return new([.. builder]);
    }
}
