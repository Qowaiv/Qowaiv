namespace Qowaiv.Mathematics;

/// <summary>Extensions on <see cref="DecimalRounding" /> rounding.</summary>
public static class DecimalRoundings
{
    extension(DecimalRounding mode)
    {
        /// <summary>Returns <see langword="true" /> if the rounding is direct; the nearest of the two options is not relevant.</summary>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsDirectRounding()
            => mode is >= DecimalRounding.Truncate and <= DecimalRounding.Floor;

        /// <summary>Returns <see langword="true" /> if rounding is to the nearest. These modes have half-way tie-breaking rule.</summary>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsNearestRounding()
            => mode is >= DecimalRounding.ToEven and <= DecimalRounding.RandomTieBreaking;
    }
}
