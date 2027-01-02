using Qowaiv.Globalization;

namespace Qowaiv;

/// <summary>Represents a month.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[SingleValueObject(SingleValueStaticOptions.All, typeof(byte))]
[OpenApiDataType(
    description: "Month(-only) notation.",
    example: "Jun",
    type: "string",
    format: "month",
    @enum: "Jan,Feb,Mar,Apr,May,Jun,Jul,Aug,Sep,Oct,Nov,Dec,?")]
[TypeConverter(typeof(MonthTypeConverter))]
#if !NETSTANDARD2_0
[System.Text.Json.Serialization.JsonConverter(typeof(Json.MonthJsonConverter))]
#endif
public readonly partial struct Month :
    IXmlSerializable,
    IFormattable,
    IEquatable<Month>,
    IComparable,
    IComparable<Month>,
    IEnumerated<Month>
{
    /// <summary>Represents an unknown (but set) month.</summary>
    public static Month Unknown => new(byte.MaxValue);

    /// <summary>Represents January (01).</summary>
    public static Month January /*...*/ => new(01);

    /// <summary>Represents February (02).</summary>
    public static Month February /*..*/ => new(02);

    /// <summary>Represents March (03).</summary>
    public static Month March /*.....*/ => new(03);

    /// <summary>Represents April (04).</summary>
    public static Month April /*.....*/ => new(04);

    /// <summary>Represents May (05).</summary>
    public static Month May /*.......*/ => new(05);

    /// <summary>Represents June (06).</summary>
    public static Month June /*......*/ => new(06);

    /// <summary>Represents July (07).</summary>
    public static Month July /*......*/ => new(07);

    /// <summary>Represents August (08).</summary>
    public static Month August /*....*/ => new(08);

    /// <summary>Represents September (09).</summary>
    public static Month September /*.*/ => new(09);

    /// <summary>Represents October (10).</summary>
    public static Month October /*..*/ => new(10);

    /// <summary>Represents November (11).</summary>
    public static Month November /*..*/ => new(11);

    /// <summary>Represents December (12).</summary>
    public static Month December /*..*/ => new(12);

    /// <inheritdoc cref="DefinedValues" />
    public static IReadOnlyCollection<Month> All { get; } = frozen(
        January,
        February,
        March,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December);

    /// <summary>Represents all months (January till December).</summary>
    public static IReadOnlyCollection<Month> DefinedValues => All;

    /// <summary>Gets the full name of the month.</summary>
    public string FullName => GetFullName(formatProvider: null);

    /// <summary>Gets the short name of the month.</summary>
    public string ShortName => GetShortName(formatProvider: null);

    /// <summary>Gets the full name of the month.</summary>
    [Pure]
    public string GetFullName(IFormatProvider? formatProvider)
        => IsEmptyOrUnknown()
            ? ToDefaultString()
            : (formatProvider as CultureInfo ?? CultureInfo.CurrentCulture).DateTimeFormat.GetMonthName(m_Value);

    /// <summary>Gets the short name of the month.</summary>
    [Pure]
    public string GetShortName(IFormatProvider? formatProvider)
        => IsEmptyOrUnknown()
            ? ToDefaultString()
            : (formatProvider as CultureInfo ?? CultureInfo.CurrentCulture).DateTimeFormat.GetAbbreviatedMonthName(m_Value);

    /// <summary>Returns the number of days for the month.</summary>
    /// <param name="year">
    /// The year to ask the number of days for.
    /// </param>
    /// <remarks>
    /// If the year of month is empty or unknown -1 is returned.
    /// </remarks>
    [Pure]
    public int Days(Year year)
        => IsKnown && year.IsKnown
            ? DateTime.DaysInMonth((int)year, m_Value)
            : -1;

    /// <summary>Deserializes the month from a JSON number.</summary>
    /// <param name="json">
    /// The JSON number to deserialize.
    /// </param>
    /// <returns>
    /// The deserialized month.
    /// </returns>
    [Pure]
    public static Month FromJson(double json) => Create((int)json);

    /// <summary>Deserializes the month from a JSON number.</summary>
    /// <param name="json">
    /// The JSON number to deserialize.
    /// </param>
    /// <returns>
    /// The deserialized month.
    /// </returns>
    [Pure]
    public static Month FromJson(long json) => Create((int)json);

    /// <summary>Serializes the month to a JSON node.</summary>
    /// <returns>
    /// The serialized JSON string.
    /// </returns>
    [Pure]
    public string? ToJson() => m_Value == default ? null : ToString("s", CultureInfo.InvariantCulture);

    /// <summary>Returns a <see cref="string" /> that represents the current month for debug purposes.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => this.DebuggerDisplay("{0:f (m)}");

    /// <summary>Returns a formatted <see cref="string" /> that represents the current month.</summary>
    /// <param name="format">
    /// The format that describes the formatting.
    /// </param>
    /// <param name="formatProvider">
    /// The format provider.
    /// </param>
    /// <remarks>
    /// The formats:
    ///
    /// f: as full name.
    /// s: as short name.
    /// M: as number with leading zero.
    /// m: as number without leading zero.
    /// </remarks>
    [Pure]
    public string ToString(string? format, IFormatProvider? formatProvider)
        => StringFormatter.TryApplyCustomFormatter(format, this, formatProvider, out string formatted)
            ? formatted
            : StringFormatter.Apply(this, format.WithDefault("f"), formatProvider, FormatTokens);

    /// <summary>Gets an XML string representation of the month.</summary>
    [Pure]
    private string ToXmlString() => ToString("s", CultureInfo.InvariantCulture);

    [Pure]
    private string ToDefaultString() => IsUnknown() ? "?" : string.Empty;

    /// <summary>The format token instructions.</summary>
    private static readonly Dictionary<char, Func<Month, IFormatProvider, string>> FormatTokens = new()
    {
        { 'f', (svo, provider) => svo.GetFullName(provider) },
        { 's', (svo, provider) => svo.GetShortName(provider) },
        { 'M', (svo, provider) => svo.IsKnown ? svo.m_Value.ToString("0", provider) : svo.ToDefaultString() },
        { 'm', (svo, provider) => svo.IsKnown ? svo.m_Value.ToString("00", provider) : svo.ToDefaultString() },
    };

    /// <summary>Casts a month to a System.Int32.</summary>
    public static explicit operator int(Month val) => val.m_Value;

    /// <summary>Casts an System.Int32 to a month.</summary>
    public static explicit operator Month(int val) => Cast.Primitive<int, Month>(TryCreate, val);

    /// <summary>Returns <see langword="true" /> if the left operator is less then the right operator, otherwise <see langword="false" />.</summary>
    public static bool operator <(Month l, Month r) => AreKnown(l, r) && l.CompareTo(r) < 0;

    /// <summary>Returns <see langword="true" /> if the left operator is greater then the right operator, otherwise <see langword="false" />.</summary>
    public static bool operator >(Month l, Month r) => AreKnown(l, r) && l.CompareTo(r) > 0;

    /// <summary>Returns <see langword="true" /> if the left operator is less then or equal the right operator, otherwise <see langword="false" />.</summary>
    public static bool operator <=(Month l, Month r) => AreKnown(l, r) && l.CompareTo(r) <= 0;

    /// <summary>Returns <see langword="true" /> if the left operator is greater then or equal the right operator, otherwise <see langword="false" />.</summary>
    public static bool operator >=(Month l, Month r) => AreKnown(l, r) && l.CompareTo(r) >= 0;

    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool AreKnown(Month l, Month r) => l.IsKnown && r.IsKnown;

    /// <summary>Converts the string to a month.
    /// A return value indicates whether the conversion succeeded.
    /// </summary>
    /// <param name="s">
    /// A string containing a month to convert.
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
    public static bool TryParse(string? s, IFormatProvider? provider, out Month result)
    {
        result = default;
        var str = s.Unify();
        if (str.IsEmpty())
        {
            return true;
        }
        else if (str.IsUnknown(provider))
        {
            result = Unknown;
            return true;
        }
        else if (byte.TryParse(s, NumberStyles.None, provider, out var n) && IsValid(n))
        {
            result = new Month(n);
            return true;
        }
        else if (ParseValues.TryGetValue(provider, str, out byte m))
        {
            result = new Month(m);
            return true;
        }
        else return false;
    }

    /// <summary>Creates a month from a Byte.</summary>
    /// <param name="val" >
    /// A decimal describing a month.
    /// </param >
    /// <exception cref="FormatException">
    /// val is not a valid month.
    /// </exception>
    [Pure]
    public static Month Create(int? val)
        => TryCreate(val, out Month result)
            ? result
            : throw new ArgumentOutOfRangeException(nameof(val), QowaivMessages.FormatExceptionMonth);

    /// <summary>Creates a month from a Byte.
    /// A return value indicates whether the conversion succeeded.
    /// </summary >
    /// <param name="val" >
    /// A decimal describing a month.
    /// </param >
    /// <returns >
    /// A month if the creation was successfully, otherwise Month.Empty.
    /// </returns >
    [Pure]
    public static Month TryCreate(int? val)
        => TryCreate(val, out Month result)
            ? result
            : default;

    /// <summary>Creates a month from a Byte.
    /// A return value indicates whether the creation succeeded.
    /// </summary >
    /// <param name="val" >
    /// A Byte describing a month.
    /// </param >
    /// <param name="result" >
    /// The result of the creation.
    /// </param >
    /// <returns >
    /// <see langword="true" /> if a month was created successfully, otherwise <see langword="false" />.
    /// </returns >
    public static bool TryCreate(int? val, out Month result)
    {
        result = Empty;

        if (!val.HasValue) { return true; }
        else if (IsValid(val.Value))
        {
            result = new Month((byte)val.Value);
            return true;
        }
        else { return false; }
    }

    /// <summary>Returns <see langword="true" /> if the val represents a valid month, otherwise <see langword="false" />.</summary>
    [Pure]
    private static bool IsValid(int? val)
        => val.HasValue
        && val >= January.m_Value
        && val <= December.m_Value;

    private static readonly MonthValues ParseValues = new();

    private sealed class MonthValues : LocalizedValues<byte>
    {
        [Pure]
        protected override Dictionary<string, byte> Init() => new()
        {
            ["JAN"] = 01, ["JANUARY"] = 1,
            ["FEB"] = 02, ["FEBRUARY"] = 2,
            ["MAR"] = 03, ["MARCH"] = 3,
            ["APR"] = 04, ["APRIL"] = 4,
            ["MAY"] = 05,
            ["JUN"] = 06, ["JUNE"] = 6,
            ["JUL"] = 07, ["JULY"] = 7,
            ["AUG"] = 08, ["AUGUST"] = 8,
            ["SEP"] = 09, ["SEPTEMBER"] = 9,
            ["OCT"] = 10, ["OCTOBER"] = 10,
            ["NOV"] = 11, ["NOVEMBER"] = 11,
            ["DEC"] = 12, ["DECEMBER"] = 12,
        };

        [Pure]
        protected override Dictionary<string, byte> AddCulture(CultureInfo culture)
        {
            var local = new Dictionary<string, byte>();
            foreach (var month in All)
            {
                var m = (byte)(int)month;
                var full = culture.DateTimeFormat.GetAbbreviatedMonthName(m).Unify();
                var shrt = culture.DateTimeFormat.GetMonthName(m).Unify();
                local[full] = m;
                local[shrt] = m;
            }
            return local;
        }
    }
}
