using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Represents a <see cref="ClaimTypes.Email"/> <see cref="Claim"/>.</summary>
[ClaimType(ClaimTypes.Email)]
[ClaimType("email")]
public sealed class EmailClaim : Claim<EmailAddress>
{
    /// <summary>Initializes a new instance of the <see cref="EmailClaim"/> class.</summary>
    public EmailClaim(string type, string raw)
        : base(GuardType(type, "email", ClaimTypes.Email), raw, ClaimValueTypes.String) { }

    /// <summary>Initializes a new instance of the <see cref="EmailClaim"/> class.</summary>
    public EmailClaim(Claim claim) : base(claim) { }

    /// <summary>Initializes a new instance of the <see cref="EmailClaim"/> class.</summary>
    public EmailClaim(string type, EmailAddress value) : this(type, value.ToString())
        => Value = value;

    /// <inheritdoc />
    protected override bool TryConvert(out EmailAddress value)
        => EmailAddress.TryParse(Raw, out value) && value.IsKnown;

    /// <summary>Converts claims all non-<see cref="EmailClaim"/>s.</summary>
    [Pure]
    internal static Claim Convert(Claim c) => c is EmailClaim ? c : new EmailClaim(c);
}
