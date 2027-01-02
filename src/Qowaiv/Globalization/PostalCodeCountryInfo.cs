namespace Qowaiv.Globalization;

/// <summary>Represents country specific postal code information.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class PostalCodeCountryInfo
{
    /// <summary>Initializes a new instance of the <see cref="PostalCodeCountryInfo" /> class.</summary>
    private PostalCodeCountryInfo(
        Country country,
        Regex? validationPattern,
        Regex? formattingSearchPattern,
        string? formattingReplacePattern,
        bool isSingleValue)
    {
        Country = country;
        ValidationPattern = validationPattern;
        FormattingSearchPattern = formattingSearchPattern;
        FormattingReplacePattern = formattingReplacePattern;
        IsSingleValue = isSingleValue;
    }

    /// <summary>Gets the country.</summary>
    public Country Country { get; }

    /// <summary>Returns <see langword="true" /> if the country has a postal code system, otherwise <see langword="false" />.</summary>
    public bool HasPostalCode => ValidationPattern != null;

    /// <summary>Returns <see langword="true" /> if the country has supports formatting, otherwise <see langword="false" />.</summary>
    public bool HasFormatting => FormattingSearchPattern != null;

    /// <summary>Returns <see langword="true" /> if the country has only one postal code, otherwise <see langword="false" />.</summary>
    public bool IsSingleValue { get; }

    /// <summary>Gets the postal code validation pattern for the country.</summary>
    private readonly Regex? ValidationPattern;

    /// <summary>Gets the postal code formatting search pattern for the country.</summary>
    private readonly Regex? FormattingSearchPattern;

    /// <summary>Gets the postal code formatting replace pattern for the country.</summary>
    private readonly string? FormattingReplacePattern;

    /// <summary>Returns <see langword="true" /> if the postal code is valid for the specified country, otherwise <see langword="false" />.</summary>
    /// <param name="postalcode">
    /// The postal code to test.
    /// </param>
    /// <remarks>
    /// Returns <see langword="false" /> if the country does not have postal codes, unless the postal code is empty.
    /// </remarks>
    [Pure]
    public bool IsValid(string? postalcode)
        => HasPostalCode
            ? !string.IsNullOrEmpty(postalcode)
                && postalcode.Unify().Matches(ValidationPattern!)
            : string.IsNullOrEmpty(postalcode);

    /// <summary>Formats the postal code.</summary>
    /// <param name="postalcode">
    /// The postal code.
    /// </param>
    /// <returns>
    /// A formatted string representing the postal code.
    /// </returns>
    /// <remarks>
    /// If the country supports formatting and if the postal code is valid
    /// for the country.
    /// </remarks>
    [Pure]
    public string Format(string postalcode) => FormattingSearchPattern switch
    {
        { } when IsValid(postalcode)
            => FormattingSearchPattern.Replace(postalcode, FormattingReplacePattern ?? string.Empty),

        _ when Unknown.TryParse(postalcode, CultureInfo.InvariantCulture, out _)
            => "?",

        _ => postalcode ?? string.Empty,
    };

    /// <summary>Gets the single value if supported, otherwise string.Empty.</summary>
    [Pure]
    public string GetSingleValue()
        => IsSingleValue && FormattingReplacePattern is { }
            ? FormattingReplacePattern
            : string.Empty;

    /// <summary>Returns a <see cref="string" /> that represents the current postal code country info for debug purposes.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay
    {
        get
        {
            var sb = new StringBuilder();
            sb.AppendFormat("Postal code[{0}], ", Country.IsoAlpha2Code);
            if (!HasPostalCode)
            {
                sb.Append("none");
            }
            else if (IsSingleValue)
            {
                sb.Append("Value: ").Append(FormattingReplacePattern);
            }
            else
            {
                sb.Append("Pattern: ").Append(ValidationPattern);

                if (HasFormatting)
                {
                    sb.Append(", Format: ").Append(FormattingReplacePattern);
                }
            }
            return sb.ToString();
        }
    }

    /// <summary>Gets countries without a postal code system.</summary>
    [Pure]
    public static IEnumerable<Country> GetCountriesWithoutPostalCode()
        => Country.GetExisting().Where(country => !country.HasPostalCodeSystem());

    /// <summary>Gets countries with postal codes with formatting.</summary>
    [Pure]
    public static IEnumerable<Country> GetCountriesWithFormatting()
        => Country.GetExisting().Where(country => GetInstance(country).HasFormatting);

    /// <summary>Gets countries with a single postal code value.</summary>
    [Pure]
    public static IEnumerable<Country> GetCountriesWithSingleValue()
        => Country.GetExisting().Where(country => GetInstance(country).IsSingleValue);

    /// <summary>Gets the postal code country info associated with the specified country.</summary>
    /// <param name="country">
    /// The specified country.
    /// </param>
    [Pure]
    public static PostalCodeCountryInfo GetInstance(Country country)
        => Instances.TryGetValue(country, out var instance)
            ? instance
            : new(country, null, null, null, false);

    /// <summary>Creates a new instance.</summary>
    /// <remarks>
    /// Used for initializing the Instances dictionary.
    /// </remarks>
    [Pure]
    private static PostalCodeCountryInfo New(
        Country country,
        [StringSyntax(StringSyntaxAttribute.Regex)] string validation,
        [StringSyntax(StringSyntaxAttribute.Regex)] string? search = null,
        [StringSyntax(StringSyntaxAttribute.Regex)] string? replace = null,
        bool isSingle = false)
        => new(
            country: country,
            validationPattern: new(validation, RegOptions.WithBackTracking, RegOptions.Timeout),
            formattingSearchPattern: string.IsNullOrEmpty(search) ? null : new(search, RegOptions.Default, RegOptions.Replacement),
            formattingReplacePattern: replace,
            isSingleValue: isSingle);

    [Pure]
    private static CountryLookup<PostalCodeCountryInfo> Init(params IEnumerable<PostalCodeCountryInfo> infos)
    {
        var lookup = new PostalCodeCountryInfo[CountryId.MaxSize];

        foreach (var info in infos)
            lookup[(int)CountryId.New(info.Country)] = info;

        return new(lookup);
    }
}
