using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Qowaiv.Linq;

public static partial class QowaivEnumerable
{
    extension(IEnumerable<Claim> claims)
    {
        /// <summary>Finds the first claim of the specified type.</summary>
        /// <typeparam name="TClaim">
        /// The claim type.
        /// </typeparam>
        /// <returns>
        /// The first matching claim, or <see langword="null"/> when no claim of that type exists.
        /// </returns>
        [Pure]
        public TClaim? FindFirst<TClaim>() where TClaim : Claim
            => claims.OfType<TClaim>().FirstOrDefault();

        /// <summary>Finds the last claim of the specified type.</summary>
        /// <typeparam name="TClaim">
        /// The claim type.
        /// </typeparam>
        /// <returns>
        /// The last matching claim, or <see langword="null"/> when no claim of that type exists.
        /// </returns>
        [Pure]
        public TClaim? FindLast<TClaim>() where TClaim : Claim
            => claims.Reverse().OfType<TClaim>().FirstOrDefault();

        /// <summary>Contains the claims of the specified type.</summary>
        /// <typeparam name="TClaim">
        /// The claim type.
        /// </typeparam>
        [Pure]
        [OverloadResolutionPriority(15)]
        public IEnumerable<TClaim> OfType<TClaim>() where TClaim : Claim
            => new ClaimEnumerable<TClaim>(claims);
    }
}
