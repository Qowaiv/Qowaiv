using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Represents an OpenID Connect <c>locale</c> <see cref="Claim"/>.</summary>
[ClaimType("locale")]
public sealed class LocalityClaim : Claim<CultureInfo>
{
    /// <summary>Initializes a new instance of the <see cref="LocalityClaim" /> class.</summary>
    public LocalityClaim(string value) : base("locale", value, ClaimValueTypes.String) { }

    /// <summary>Initializes a new instance of the <see cref="LocalityClaim"/> class.</summary>
    public LocalityClaim(CultureInfo value) : this(value.ToString())
        => Value = Guard.NotNull(value);

    /// <summary>Initializes a new instance of the <see cref="LocalityClaim"/> class.</summary>
    public LocalityClaim(Claim claim) : base(claim) { }

    /// <inheritdoc />
    protected override bool TryConvert([NotNullWhen(true)] out CultureInfo value)
    {
        try
        {
            value = new(Raw);
            return true;
        }
        catch
        {
            // Not a valid culture.
            value = CultureInfo.InvariantCulture;
            return false;
        }
    }

    /// <summary>Converts claims all non-<see cref="LocalityClaim"/>s.</summary>
    [Pure]
    internal static Claim Convert(Claim c) => c is LocalityClaim ? c : new LocalityClaim(c);
}
