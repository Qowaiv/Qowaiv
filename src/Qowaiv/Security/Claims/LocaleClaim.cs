using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Represents an OpenID Connect <c>locale</c> <see cref="Claim"/>.</summary>
[ClaimType("locale")]
public sealed class LocaleClaim : Claim<CultureInfo>
{
    /// <summary>Initializes a new instance of the <see cref="LocaleClaim" /> class.</summary>
    public LocaleClaim(string raw) : base("locale", raw, ClaimValueTypes.String) { }

    /// <summary>Initializes a new instance of the <see cref="LocaleClaim"/> class.</summary>
    public LocaleClaim(CultureInfo value) : this(value.ToString())
        => Value = Guard.NotNull(value);

    /// <summary>Initializes a new instance of the <see cref="LocaleClaim"/> class.</summary>
    public LocaleClaim(Claim claim) : base(claim) { }

    /// <inheritdoc />
    protected override bool TryConvert([NotNullWhen(true)] out CultureInfo value)
    {
        try
        {
            value = new(Raw);
            return value.Name is { Length: > 0 };
        }
        catch
        {
            // Not a valid culture.
            value = default!;
            return false;
        }
    }

    /// <summary>Converts all non-<see cref="LocaleClaim"/>s.</summary>
    [Pure]
    internal static Claim Convert(Claim c) => c is LocaleClaim ? c : new LocaleClaim(c);
}
