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
            if (claims is ClaimCollection collection)
            {
                return collection.FindFirst<TClaim>();
            }
            else
            {
                converter ??= ClaimConverter.Global;
                return claims.Select(converter.Convert).OfType<TClaim>().FirstOrDefault();
            }
        }

        /// <inheritdoc cref="ClaimCollection.FindLast{TClaim}" />
        [Pure]
        public TClaim? FindLast<TClaim>() where TClaim : Claim
            => claims.FindLast<TClaim>(null);

        /// <inheritdoc cref="ClaimCollection.FindLast{TClaim}" />
        [Pure]
        public TClaim? FindLast<TClaim>(ClaimConverter? converter) where TClaim : Claim
        {
            if (claims is ClaimCollection collection)
            {
                return collection.FindLast<TClaim>();
            }
            else
            {
                converter ??= ClaimConverter.Global;
                return claims.Select(converter.Convert).OfType<TClaim>().LastOrDefault();
            }
        }
    }
}
