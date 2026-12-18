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
            => new ClaimEnumerable<TClaim>(claims, converter);
    }
}
