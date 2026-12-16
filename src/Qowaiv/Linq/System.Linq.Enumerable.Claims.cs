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
        {
            converter ??= ClaimConverter.Global;
            return claims is ClaimCollection collection && converter == ClaimConverter.Global
                ? collection.FindFirst<TClaim>()
                : Enumerable.OfType<TClaim>(claims.Select(converter.Convert)).FirstOrDefault();
        }

        /// <inheritdoc cref="ClaimCollection.FindLast{TClaim}" />
        [Pure]
        public TClaim? FindLast<TClaim>() where TClaim : Claim
            => claims.FindLast<TClaim>(null);

        /// <inheritdoc cref="ClaimCollection.FindLast{TClaim}" />
        [Pure]
        public TClaim? FindLast<TClaim>(ClaimConverter? converter) where TClaim : Claim
        {
            converter ??= ClaimConverter.Global;
            return claims is ClaimCollection collection && converter == ClaimConverter.Global
                ? collection.FindLast<TClaim>()
                : Enumerable.OfType<TClaim>(claims.Select(converter.Convert)).LastOrDefault();
        }

        /// <inheritdoc cref="ClaimCollection.OfType{TClaim}" />
        [Pure]
        [OverloadResolutionPriority(15)]
        public IEnumerable<TClaim> OfType<TClaim>() where TClaim : Claim
            => claims.OfType<TClaim>(null);

        /// <inheritdoc cref="ClaimCollection.OfType{TClaim}" />
        [Pure]
        public IEnumerable<TClaim> OfType<TClaim>(ClaimConverter? converter) where TClaim : Claim
        {
            converter ??= ClaimConverter.Global;
            return claims is ClaimCollection collection && converter == ClaimConverter.Global
                ? collection.OfType<TClaim>()
                : Enumerable.OfType<TClaim>(claims.Select(converter.Convert));
        }
    }
}
