using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Represents a <see cref="ClaimTypes.DateOfBirth"/> <see cref="Claim"/>.</summary>
[ClaimType(ClaimTypes.DateOfBirth)]
[ClaimType("birthdate")]
public sealed class DateOfBirthClaim : Claim<Date>
{
    /// <summary>Initializes a new instance of the <see cref="DateOfBirthClaim"/> class.</summary>
    public DateOfBirthClaim(string type, string raw)
        : base(GuardType(type, "birthdate", ClaimTypes.DateOfBirth), raw, ClaimValueTypes.Date) { }

    /// <summary>Initializes a new instance of the <see cref="DateOfBirthClaim"/> class.</summary>
    public DateOfBirthClaim(string type, Date value)
        : this(type, value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
        => Value = value;

    /// <summary>Initializes a new instance of the <see cref="DateOfBirthClaim"/> class.</summary>
    public DateOfBirthClaim(Claim claim) : base(claim) { }

    /// <inheritdoc />
    protected override bool TryConvert(out Date value)
        => Date.TryParse(Raw, CultureInfo.InvariantCulture, out value);

    /// <summary>Converts claims all non-<see cref="DateOfBirthClaim"/>s.</summary>
    [Pure]
    internal static Claim Convert(Claim c) => c is DateOfBirthClaim ? c : new DateOfBirthClaim(c);
}
