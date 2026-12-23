using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Helper to iterate through <see cref="Claim"/>s.</summary>
/// <typeparam name="TClaim">
/// The claim type to handle.
/// </typeparam>
internal readonly struct ClaimEnumerable<TClaim>(IEnumerable<Claim> claims) : IEnumerable<TClaim> where TClaim : Claim
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly IEnumerable<Claim> Claims = claims;

    private readonly ClaimInfo Info = ClaimConverter.Global.TryAdd(typeof(TClaim), out _);

    /// <inheritdoc />
    [Pure]
    public IEnumerator<TClaim> GetEnumerator()
        => Info.HasValue
            ? new Enumerator(Claims.GetEnumerator(), Info)
            : Enumerable.OfType<TClaim>(Claims).GetEnumerator();

    /// <inheritdoc />
    [Pure]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Enumerates a collection of <see cref="Claim"/>s.</summary>
    /// <remarks>
    /// A claim is yielded if
    /// 1. It is already of the requested <typeparamref name="TClaim"/>,
    /// 2. It has a supported claim type and the conversion results in <typeparamref name="TClaim"/>.
    /// </remarks>
    public struct Enumerator(IEnumerator<Claim> iterator, ClaimInfo info) : IEnumerator<TClaim>
    {
        private readonly IEnumerator<Claim> Iterator = iterator;
        private readonly ClaimInfo Info = info;

        /// <inheritdoc />
        public TClaim Current { get; private set; } = null!;

        /// <inheritdoc />
        readonly object IEnumerator.Current => Current;

        /// <inheritdoc />
        [Impure]
        public bool MoveNext()
        {
            while (Iterator.MoveNext())
            {
                if (Iterator.Current is { } claim &&
                    (claim as TClaim ?? Convert(claim)) is { } typed)
                {
                    Current = typed;
                    return true;
                }
            }
            return false;
        }

        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private readonly TClaim? Convert(Claim claim)
            => Info.ClaimTypes?.Contains(claim.Type) is true
                ? Info.Converts(claim) as TClaim
                : null;

        /// <inheritdoc />
        public readonly void Dispose() => Iterator.Dispose();

        /// <inheritdoc />
        [DoesNotReturn]
        public readonly void Reset() => throw new NotSupportedException();
    }
}
