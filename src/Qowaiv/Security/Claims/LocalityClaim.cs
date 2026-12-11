using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Represents a <see cref="ClaimTypes.Locality"/> <see cref="Claim"/>.</summary>
[ClaimType(ClaimTypes.Locality)]
[ClaimType("locale")]
public sealed class LocalityClaim : Claim<CultureInfo>
{
    /// <summary>Initializes a new instance of the <see cref="LocalityClaim" /> class.</summary>
    public LocalityClaim(string value) : base(ClaimTypes.Locality, value, ClaimValueTypes.String) { }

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
}
