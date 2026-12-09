#if !NETSTANDARD2_0

namespace Qowaiv;

public readonly partial struct Date : IEquatable<DateOnly>
{
    /// <inheritdoc />
    [Pure]
    public bool Equals(DateOnly other) => DateOnly.FromDateTime(m_Value) == other;

    /// <summary>Casts a <see cref="Date" /> implicitly to a <see cref="DateOnly" />.</summary>
    public static implicit operator DateOnly(Date date) => DateOnly.FromDayNumber(date.DayNumber);

    /// <summary>Casts a <see cref="DateOnly" /> explicitly to a <see cref="Date" />.</summary>
    public static explicit operator Date(DateOnly date) => new(date.Year, date.Month, date.Day);
}

#endif
