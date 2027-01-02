#pragma warning disable S1210
// "Equals" and the comparison operators should be overridden when implementing "IComparable"
// See README.md => Sortable

namespace Qowaiv.Locale.NL;

/// <summary>Represents a Burgerservicenummer (BSN).</summary>
/// <remarks>
/// The Burgerservicenummer (BSN) was introduced in the Netherlands on
/// 26 November 2007. It is a unique personal number that is numerically equal
/// to the former sofinummer, but has a different legal basis that allows for
/// broader use.
///
/// A Burgerservicenummer consists of nine digits and satisfies a variant of
/// the elfproef (eleven test): if the Burgerservicenummer is represented by
/// ABCDEFGHI, then:<br/>
/// (9*A + 8*B + 7*C + 6*D + 5*E + 4*F + 3*G + 2*H - 1*I) % 11 = 0
///
/// When a personal number is used in communications between a citizen and the
/// government, it may only be the BSN.
///
/// Everyone with a multiple relationship with the government who can be
/// identified and is registered in the Municipal Personal Records Database
/// (GBA) or the (yet to be realised) Registration of Non-Residents (RNI)
/// receives a BSN.
///
/// When exchanging data between government organisations, only the BSN may be
/// used (except for the A-number when exchanging GBA data).
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[Serializable]
[SingleValueObject(SingleValueStaticOptions.All, typeof(long))]
[OpenApiDataType(description: "Burgerservicenummer", type: "string", format: "bsn", example: "111222333", pattern: "[0-9]{8,9}")]
[TypeConverter(typeof(Conversion.BurgerservicenummerTypeConverter))]
#if NET10_0_OR_GREATER
[System.Text.Json.Serialization.JsonConverter(typeof(Json.BurgerservicenummerJsonConverter))]
#endif
public readonly partial struct Burgerservicenummer : IXmlSerializable, IFormattable, IEquatable<Burgerservicenummer>, IComparable, IComparable<Burgerservicenummer>
{
    /// <summary>Represents an unknown (but set) Burgerservicenummer (9999.99.999).</summary>
    public static Burgerservicenummer Unknown => new(9999_99_999);

    /// <summary>Returns a <see cref="string" /> that represents the Burgerservicenummer for DEBUG purposes.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => this.DebuggerDisplay("{0:F}");

    /// <summary>Returns a formatted <see cref="string" /> that represents the Burgerservicenummer.</summary>
    /// <param name="format">
    /// The format that describes the formatting.
    /// </param>
    /// <param name="formatProvider">
    /// The format provider.
    /// </param>
    [Pure]
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (StringFormatter.TryApplyCustomFormatter(format, this, formatProvider, out string formatted))
        {
            return formatted;
        }
        Span<char> s = stackalloc char[11];
        TryFormat(s, out var written, format.AsSpan(), null);
        return s[..written].ToString();
    }

    /// <summary>Gets an XML string representation of the Burgerservicenummer.</summary>
    [Pure]
    private string ToXmlString() => ToString(CultureInfo.InvariantCulture);

    /// <summary>Serializes the Burgerservicenummer to a JSON node.</summary>
    /// <returns>
    /// The serialized JSON string.
    /// </returns>
    [Pure]
    public string? ToJson() => m_Value == default ? null : ToString(CultureInfo.InvariantCulture);

    /// <summary>Deserializes the Burgerservicenummer from a JSON number.</summary>
    /// <param name="json">
    /// The JSON number to deserialize.
    /// </param>
    /// <returns>
    /// The deserialized Burgerservicenummer.
    /// </returns>
    [Pure]
    public static Burgerservicenummer FromJson(long json) => Create(json);

    /// <summary>Casts the Burgerservicenummer to a <see cref="ulong" />.</summary>
    public static explicit operator long(Burgerservicenummer val) => val.m_Value;

    /// <summary>Casts a <see cref="ulong" /> to a Burgerservicenummer.</summary>
    public static explicit operator Burgerservicenummer(long val) => Create(val);

    /// <summary>Converts the <see cref="string" /> to <see cref="Burgerservicenummer" />.
    /// A return value indicates whether the conversion succeeded.
    /// </summary>
    /// <param name="s">
    /// A string containing the Burgerservicenummer to convert.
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
    [Pure]
    public static bool TryParse(string? s, IFormatProvider? provider, out Burgerservicenummer result)
        => TryParse(s.AsSpan(), provider, out result);

    /// <summary>Tries to create a Burgerservicenummer.</summary>
    /// <param name="value">
    /// The number describing a Burgerservicenummer.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Not a Burgerservicenummer.
    /// </exception>
    [Pure]
    public static Burgerservicenummer Create(long value)
        => TryCreate(value)
        ?? throw new ArgumentOutOfRangeException(nameof(value), QowaivMessages.FormatExceptionBurgerservicenummer);

    /// <summary>Tries to create a Burgerservicenummer.</summary>
    /// <param name="value">
    /// The number describing a Burgerservicenummer.
    /// </param>
    /// <returns>
    /// A Burgerservicenummer when valid, otherwise <see langword="null" />.
    /// </returns>
    [Pure]
    public static Burgerservicenummer? TryCreate(long value)
        => Elfproef.IsValid(value)
            ? new(value)
            : null;
}

#if NETSTANDARD2_0
public readonly partial struct Burgerservicenummer
#else
public readonly partial struct Burgerservicenummer : ISpanParsable<Burgerservicenummer>, ISpanFormattable
#endif
{
    /// <summary>
    /// Tries to format the value of the current instance into the provided span of characters.
    /// </summary>
    /// <param name="destination">
    /// The span in which to write this instance's value formatted as a span of characters.
    /// </param>
    /// <param name="charsWritten">
    /// When this method returns, contains the number of characters that were written
    /// in destination.
    /// </param>
    /// <param name="format">
    /// A span containing the characters that represent a standard or custom format string
    /// that defines the acceptable format for destination.
    /// </param>
    /// <param name="provider">
    /// An optional object that supplies culture-specific formatting information for
    /// destination.
    /// </param>
    /// <returns>
    /// <see langword="true" /> if the formatting was successful; otherwise, <see langword="false" />.
    /// </returns>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => Elfproef.TryFormat(m_Value, destination, out charsWritten, format, provider);

    /// <summary>Tries to parse a span of characters into a Burgerservicenummer.</summary>
    /// <param name="s">
    /// The span of characters to parse.
    /// </param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information about s.
    /// </param>
    /// <param name="result">
    /// When this method returns, contains the result of successfully parsing s, or an
    /// undefined value on failure.
    /// </param>
    /// <returs>
    /// <see langword="true" /> if s was successfully parsed; otherwise, <see langword="false" />.
    /// </returs>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Burgerservicenummer result)
    {
        result = default;
        s = s.Trim();

        if (s is { Length: 0 })
        {
            return true;
        }
        else if (Elfproef.TryParse(s, out var value))
        {
            result = new Burgerservicenummer(value);
            return true;
        }
        else if (Qowaiv.Unknown.TryParse(s, provider, out _))
        {
            result = Unknown;
            return true;
        }
        else return false;
    }

    /// <summary>Parses a span of characters into a Burgerservicenummer.</summary>
    /// <param name="s">
    /// The span of characters to parse.
    /// </param>
    /// <param name="provider">
    /// An object that provides culture-specific formatting information about s.
    /// </param>
    /// <returns>
    /// The result of parsing s.
    /// </returns>
    /// <exception cref="FormatException">
    /// s is not in the correct format.
    /// </exception>
    [Pure]
    public static Burgerservicenummer Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        => TryParse(s, provider, out var bsn)
            ? bsn
            : throw Unparsable.ForValue<Burgerservicenummer>(s.ToString(), QowaivMessages.FormatExceptionBurgerservicenummer);
}
