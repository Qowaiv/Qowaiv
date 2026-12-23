using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Represents a <see cref="ClaimTypes.PostalCode"/> <see cref="Claim"/>.</summary>
[ClaimType(ClaimTypes.PostalCode)]
[ClaimType("postal_code")]
public sealed class PostalCodeClaim : Claim<PostalCode>
{
    /// <summary>Initializes a new instance of the <see cref="PostalCodeClaim"/> class.</summary>
    public PostalCodeClaim(string type, string raw)
        : base(GuardType(type, "postal_code", ClaimTypes.PostalCode), raw, ClaimValueTypes.String) { }

    /// <summary>Initializes a new instance of the <see cref="PostalCodeClaim"/> class.</summary>
    public PostalCodeClaim(Claim claim) : base(claim) { }

    /// <summary>Initializes a new instance of the <see cref="PostalCodeClaim"/> class.</summary>
    public PostalCodeClaim(string type, PostalCode value) : this(type, value.ToString())
        => Value = value;

    /// <inheritdoc />
    protected override bool TryConvert(out PostalCode value)
        => PostalCode.TryParse(Raw, out value);

    /// <summary>Converts claims all non-<see cref="PostalCodeClaim"/>s.</summary>
    [Pure]
    internal static Claim Convert(Claim c) => c is PostalCodeClaim ? c : new PostalCodeClaim(c);
}
