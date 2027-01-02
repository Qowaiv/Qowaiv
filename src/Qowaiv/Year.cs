namespace Qowaiv;

/// <summary>Represents a year.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[SingleValueObject(SingleValueStaticOptions.All, typeof(short))]
[OpenApiDataType(
    description: "Year(-only) notation.",
    example: 1983,
    type: "integer",
    format: "year")]
[TypeConverter(typeof(YearTypeConverter))]
#if NET10_0_OR_GREATER
[System.Text.Json.Serialization.JsonConverter(typeof(Json.YearJsonConverter))]
#endif
public readonly partial struct Year : IXmlSerializable, IFormattable, IEquatable<Year>, IComparable, IComparable<Year>
#if NET10_0_OR_GREATER
    , IMinMaxValue<Year>
#endif
{
    /// <summary>Represents an unknown (but set) year.</summary>
    public static Year Unknown => new(short.MaxValue);

    /// <summary>Represents the smallest possible year 1.</summary>
    public static Year MinValue => new(1);

    /// <summary>Represents the largest possible year 9999.</summary>
    public static Year MaxValue => new(9999);

    /// <summary>Returns an indication whether the specified year is a leap year.</summary>
    /// <returns>
    /// <see langword="true" /> if year is a leap year; otherwise, <see langword="false" />.
    /// </returns>
    public bool IsLeapYear => !IsEmptyOrUnknown() && DateTime.IsLeapYear(m_Value);

    /// <summary>Deserializes the year from a JSON number.</summary>
    /// <param name="json">
    /// The JSON number to deserialize.
    /// </param>
    /// <returns>
    /// The deserialized year.
    /// </returns>
    [Pure]
    public static Year FromJson(double json) => Create(Cast.ToInt<Year>(json));

    /// <summary>Deserializes the year from a JSON number.</summary>
    /// <param name="json">
    /// The JSON number to deserialize.
    /// </param>
    /// <returns>
    /// The deserialized year.
    /// </returns>
    [Pure]
    public static Year FromJson(long json) => Create(Cast.ToInt<Year>(json));

    /// <summary>Serializes the year to a JSON node.</summary>
    /// <returns>
    /// The serialized JSON node.
    /// </returns>
    [Pure]
    public object? ToJson() => this switch
    {
        { HasValue: false } => null,
        { IsKnown: false } => "?",
        _ => (long)m_Value,
    };

    /// <summary>Returns a <see cref="string" /> that represents the current year for debug purposes.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => this.DebuggerDisplay("{0}");

    /// <summary>Returns a formatted <see cref="string" /> that represents the current year.</summary>
    /// <param name="format">
    /// The format that describes the formatting.
    /// </param>
    /// <param name="formatProvider">
    /// The format provider.
    /// </param>
    [Pure]
    public string ToString(string? format, IFormatProvider? formatProvider) => format switch
    {
        _ when StringFormatter.TryApplyCustomFormatter(format, this, formatProvider, out string formatted) => formatted,
        _ when !HasValue => string.Empty,
        _ when !IsKnown => "?",
        _ => m_Value.ToString(format, formatProvider),
    };

    /// <summary>Gets an XML string representation of the year.</summary>
    [Pure]
    private string ToXmlString() => ToString(CultureInfo.InvariantCulture);

    /// <summary>Returns <see langword="true" /> if the left operator is less then the right operator, otherwise <see langword="false" />.</summary>
    public static bool operator <(Year l, Year r) => AreKnown(l, r) && l.CompareTo(r) < 0;

    /// <summary>Returns <see langword="true" /> if the left operator is greater then the right operator, otherwise <see langword="false" />.</summary>
    public static bool operator >(Year l, Year r) => AreKnown(l, r) && l.CompareTo(r) > 0;

    /// <summary>Returns <see langword="true" /> if the left operator is less then or equal the right operator, otherwise <see langword="false" />.</summary>
    public static bool operator <=(Year l, Year r) => AreKnown(l, r) && l.CompareTo(r) <= 0;

    /// <summary>Returns <see langword="true" /> if the left operator is greater then or equal the right operator, otherwise <see langword="false" />.</summary>
    public static bool operator >=(Year l, Year r) => AreKnown(l, r) && l.CompareTo(r) >= 0;

    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool AreKnown(Year l, Year r) => l.IsKnown && r.IsKnown;

    /// <summary>Casts a year to a System.Int32.</summary>
    public static explicit operator int(Year val) => val.m_Value;

    /// <summary>Casts an System.Int32 to a year.</summary>
    public static explicit operator Year(int val) => Cast.Primitive<int, Year>(TryCreate, val);

    /// <summary>Converts the string to a year.
    /// A return value indicates whether the conversion succeeded.
    /// </summary>
    /// <param name="s">
    /// A string containing a year to convert.
    /// </param>
    /// <param name="provider">
    /// The specified format provider.
    /// </param>
    /// <param name="result">
    /// The result of the parsing.
    /// </param>
    /// <returns>
    /// <see langword="true" /> if the string was converted successfully, otherwise <see langword="false" />.
    /// </returns>
    public static bool TryParse(string? s, IFormatProvider? provider, out Year result)
    {
        result = default;
        if (string.IsNullOrEmpty(s))
        {
            return true;
        }
        else if (short.TryParse(s, NumberStyles.None, provider, out var year)
            && year >= MinValue.m_Value
            && year <= MaxValue.m_Value)
        {
            result = new(year);
            return true;
        }
        else if (s.IsUnknown(provider))
        {
            result = Unknown;
            return true;
        }
        else return false;
    }

    /// <summary>Creates a year from a Int32. </summary >
    /// <param name="val" >
    /// A decimal describing a year.
    /// </param >
    /// <exception cref="FormatException" >
    /// val is not a valid year.
    /// </exception >
    [Pure]
    public static Year Create(int? val)
        => TryCreate(val, out Year result)
            ? result
            : throw new ArgumentOutOfRangeException(nameof(val), QowaivMessages.FormatExceptionYear);

    /// <summary>Creates a year from a Int32.
    /// A return value indicates whether the conversion succeeded.
    /// </summary >
    /// <param name="val" >
    /// A decimal describing a year.
    /// </param >
    /// <returns >
    /// A year if the creation was successfully, otherwise Year.Empty.
    /// </returns >
    [Pure]
    public static Year TryCreate(int? val)
        => TryCreate(val, out Year result)
            ? result
            : default;

    /// <summary>Creates a year from a Int32.
    /// A return value indicates whether the creation succeeded.
    /// </summary >
    /// <param name="val" >
    /// A Int32 describing a year.
    /// </param >
    /// <param name="result" >
    /// The result of the creation.
    /// </param >
    /// <returns >
    /// <see langword="true" /> if a year was created successfully, otherwise <see langword="false" />.
    /// </returns >
    public static bool TryCreate(int? val, out Year result)
    {
        result = default;

        if (!val.HasValue)
        {
            return true;
        }
        else if (IsValid(val.Value))
        {
            result = new Year((short)val.Value);
            return true;
        }
        else return false;
    }

    /// <summary>Returns <see langword="true" /> if the val represents a valid year, otherwise <see langword="false" />.</summary>
    [Pure]
    private static bool IsValid(int? val)
        => val.HasValue
        && val.Value >= MinValue.m_Value
        && val.Value <= MaxValue.m_Value;
}
