using Qowaiv.Globalization;
using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Represents a <see cref="ClaimTypes.Country"/> <see cref="Claim"/>.</summary>
[ClaimType(ClaimTypes.Country)]
[ClaimType("country")]
public sealed class CountryClaim : Claim<Country>
{
    /// <summary>Initializes a new instance of the <see cref="CountryClaim" /> class.</summary>
    public CountryClaim(string value) : base(ClaimTypes.Country, value, ClaimValueTypes.String) { }

    /// <summary>Initializes a new instance of the <see cref="CountryClaim"/> class.</summary>
    public CountryClaim(Country value) : this(value.ToString())
        => Value = value;

    /// <summary>Initializes a new instance of the <see cref="CountryClaim"/> class.</summary>
    public CountryClaim(Claim claim) : base(claim) { }

    /// <inheritdoc />
    protected override bool TryConvert(out Country value)
        => Country.TryParse(Raw, out value);

    /// <summary>Converts claims all non-<see cref="CountryClaim"/>s.</summary>
    [Pure]
    internal static Claim Convert(Claim c) => c is CountryClaim ? c : new CountryClaim(c);
}
