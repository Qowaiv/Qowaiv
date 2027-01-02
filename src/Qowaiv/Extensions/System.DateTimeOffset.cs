namespace Qowaiv.Extensions;

/// <summary>Extensions on <see cref="DateTimeOffset" />.</summary>
public static class QowaivDateTimeOffset
{
    extension(DateTimeOffset d)
    {
        /// <summary>Returns a new date time offset that adds the value of the specified <see cref="DateSpan" />
        /// to the value of this instance.
        /// </summary>
        /// <param name="value">
        /// A <see cref="DateSpan" /> object that represents a positive or negative time interval.
        /// </param>
        /// <returns>
        /// A new date whose value is the sum of the date and time represented
        /// by this instance and the time interval represented by value.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The resulting date is less than <see cref="DateTimeOffset.MinValue" /> or greater
        /// than <see cref="DateTime.MaxValue" />.
        /// </exception>
        [Pure]
        public DateTimeOffset Add(DateSpan value) => d.Add(value, DateSpanSettings.Default);

        /// <summary>Returns a new date time that adds the value of the specified <see cref="DateSpan" />
        /// to the value of this instance.
        /// </summary>
        /// <param name="value">
        /// A <see cref="DateSpan" /> object that represents a positive or negative time interval.
        /// </param>
        /// <param name="settings">
        /// If <see cref="DateSpanSettings.DaysFirst" /> days are added first, if <see cref="DateSpanSettings.Default" /> days are added second.
        /// </param>
        /// <returns>
        /// A new date whose value is the sum of the date represented
        /// by this instance and the time interval represented by value.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The resulting date is less than <see cref="DateTimeOffset.MinValue" /> or greater
        /// than <see cref="DateTimeOffset.MaxValue" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The provided settings have different value then <see cref="DateSpanSettings.DaysFirst" /> or <see cref="DateSpanSettings.Default" />.
        /// </exception>
        [Pure]
        public DateTimeOffset Add(DateSpan value, DateSpanSettings settings) => settings switch
        {
            DateSpanSettings.DaysFirst => d.AddDays(value.Days).AddMonths(value.TotalMonths),
            DateSpanSettings.Default => d.AddMonths(value.TotalMonths).AddDays(value.Days),
            _ => throw new ArgumentOutOfRangeException(nameof(settings), QowaivMessages.ArgumentOutOfRangeException_AddDateSpan),
        };

        /// <summary>Returns a new date time that adds the value of the specified <see cref="MonthSpan" />
        /// to the value of this instance.
        /// </summary>
        /// <param name="value">
        /// A <see cref="MonthSpan" /> object that represents a positive or negative time interval.
        /// </param>
        /// <returns>
        /// A new date whose value is the sum of the date and time represented
        /// by this instance and the time interval represented by value.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The resulting date is less than <see cref="DateTimeOffset.MinValue" /> or greater
        /// than <see cref="DateTimeOffset.MaxValue" />.
        /// </exception>
        [Pure]
        public DateTimeOffset Add(MonthSpan value) => d.AddMonths(value.TotalMonths);

        /// <summary>Returns <see langword="true" /> if the date is in the specified month, otherwise <see langword="false" />.</summary>
        /// <param name="month">
        /// The <see cref="Month" /> the date should be in.
        /// </param>
        [Pure]
        public bool IsIn(Month month) => !month.IsEmptyOrUnknown() && d.Month == (int)month;

        /// <summary>Returns <see langword="true" /> if the date is in the specified year, otherwise <see langword="false" />.</summary>
        /// <param name="year">
        /// The <see cref="Year" /> the date should be in.
        /// </param>
        [Pure]
        public bool IsIn(Year year) => !year.IsEmptyOrUnknown() && d.Year == (int)year;

        /// <summary>Returns the <see cref="LocalDateTime" /> representation of the date time offset.</summary>
        [Pure]
        public LocalDateTime ToLocal() => new(d.Ticks);
    }
}
