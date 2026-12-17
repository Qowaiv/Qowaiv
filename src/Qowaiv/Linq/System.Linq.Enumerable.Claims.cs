using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Qowaiv.Linq;

public static partial class QowaivEnumerable
{
    extension(IEnumerable<Claim> claims)
    {
        /// <inheritdoc cref="ClaimCollection.FindFirst{TClaim}" />
        [Pure]
        public TClaim? FindFirst<TClaim>() where TClaim : Claim
            => claims.FindFirst<TClaim>(null);

        /// <inheritdoc cref="ClaimCollection.FindFirst{TClaim}" />
        [Pure]
        public TClaim? FindFirst<TClaim>(ClaimConverter? converter) where TClaim : Claim
            => claims.OfType<TClaim>(converter).FirstOrDefault();

        /// <inheritdoc cref="ClaimCollection.FindLast{TClaim}" />
        [Pure]
        public TClaim? FindLast<TClaim>() where TClaim : Claim
            => claims.FindLast<TClaim>(null);

        /// <inheritdoc cref="ClaimCollection.FindLast{TClaim}" />
        [Pure]
        public TClaim? FindLast<TClaim>(ClaimConverter? converter) where TClaim : Claim
            => claims.Reverse().OfType<TClaim>(converter).FirstOrDefault();

        /// <inheritdoc cref="ClaimCollection.OfType{TClaim}" />
        [Pure]
        [OverloadResolutionPriority(15)]
        public IEnumerable<TClaim> OfType<TClaim>() where TClaim : Claim
            => claims.OfType<TClaim>(null);

        /// <inheritdoc cref="ClaimCollection.OfType{TClaim}" />
        [Pure]
        public IEnumerable<TClaim> OfType<TClaim>(ClaimConverter? converter) where TClaim : Claim
            => new ClaimIterator<TClaim>(claims.GetEnumerator(), converter);
    }

    private struct ClaimIterator<TClaim>(IEnumerator<Claim> iterator, ClaimConverter? converter)
        : IEnumerator<TClaim>, IEnumerable<TClaim> where TClaim : Claim
    {
        private readonly IEnumerator<Claim> Iterator = iterator;
        private readonly ClaimConverter Converter = converter ?? ClaimConverter.Global;

        public TClaim Current { get; private set; } = null!;

        readonly object IEnumerator.Current => Current;

        [Impure]
        public bool MoveNext()
        {
            while (Iterator.MoveNext())
            {
                if (Iterator.Current is { } claim &&
                    (claim as TClaim ?? Converter.Convert<TClaim>(claim)) is { } typed)
                {
                    Current = typed;
                    return true;
                }
            }
            return false;
        }

        [DoesNotReturn]
        public readonly void Reset() => throw new NotSupportedException();

        public readonly void Dispose() => Iterator.Dispose();

        [Pure]
        public readonly IEnumerator<TClaim> GetEnumerator() => this;

        [Pure]
        readonly IEnumerator IEnumerable.GetEnumerator() => this;
    }
}
