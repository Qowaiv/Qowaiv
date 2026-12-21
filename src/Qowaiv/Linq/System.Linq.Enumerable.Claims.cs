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
            => claims.FindFirst<TClaim>(null);

        /// <summary>Finds the first claim of the specified type.</summary>
        /// <typeparam name="TClaim">
        /// The claim type.
        /// </typeparam>
        /// <param name="converter">
        /// The converter to apply (<see cref="ClaimConverter.Global"/> if <see langword="null"/>).
        /// </param>
        /// <returns>
        /// The first matching claim, or <see langword="null"/> when no claim of that type exists.
        /// </returns>
        [Pure]
        public TClaim? FindFirst<TClaim>(ClaimConverter? converter) where TClaim : Claim
            => claims.OfType<TClaim>(converter).FirstOrDefault();

        /// <summary>Finds the last claim of the specified type.</summary>
        /// <typeparam name="TClaim">
        /// The claim type.
        /// </typeparam>
        /// <returns>
        /// The last matching claim, or <see langword="null"/> when no claim of that type exists.
        /// </returns>
        [Pure]
        public TClaim? FindLast<TClaim>() where TClaim : Claim
            => claims.FindLast<TClaim>(null);

        /// <summary>Finds the last claim of the specified type.</summary>
        /// <typeparam name="TClaim">
        /// The claim type.
        /// </typeparam>
        /// <param name="converter">
        /// The converter to apply (<see cref="ClaimConverter.Global"/> if <see langword="null"/>).
        /// </param>
        /// <returns>
        /// The last matching claim, or <see langword="null"/> when no claim of that type exists.
        /// </returns>
        [Pure]
        public TClaim? FindLast<TClaim>(ClaimConverter? converter) where TClaim : Claim
            => claims.Reverse().OfType<TClaim>(converter).FirstOrDefault();

        /// <summary>Contains the claims of the specified type.</summary>
        /// <typeparam name="TClaim">
        /// The claim type.
        /// </typeparam>
        [Pure]
        [OverloadResolutionPriority(15)]
        public IEnumerable<TClaim> OfType<TClaim>() where TClaim : Claim
            => claims.OfType<TClaim>(null);

        /// <summary>Contains the claims of the specified type.</summary>
        /// <param name="converter">
        /// The converter to apply (<see cref="ClaimConverter.Global"/> if null).
        /// </param>
        /// <typeparam name="TClaim">
        /// The claim type.
        /// </typeparam>
        [Pure]
        public IEnumerable<TClaim> OfType<TClaim>(ClaimConverter? converter) where TClaim : Claim
            => new ClaimEnumerable<TClaim>(claims, converter);
    }
}
