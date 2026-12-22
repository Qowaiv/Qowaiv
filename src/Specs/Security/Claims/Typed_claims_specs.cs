using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.Typed_claims_specs;

public class Converts_from_string
{
    [Test]
    public void Country()
    {
        var claim = new CountryClaim("NL");

        claim.Type.Should().Be(ClaimTypes.Country);
        claim.ValueType.Should().Be(ClaimValueTypes.String);
        claim.Raw.Should().Be("NL");
        claim.Value.Should().Be(Qowaiv.Globalization.Country.NL);
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void Date_of_birth()
    {
        var claim = new DateOfBirthClaim("1942-11-27");

        claim.Type.Should().Be(ClaimTypes.DateOfBirth);
        claim.ValueType.Should().Be(ClaimValueTypes.Date);
        claim.Raw.Should().Be("1942-11-27");
        claim.Value.Should().Be(new Date(1942, 11, 27));
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void Email()
    {
        var claim = new EmailClaim("info@qowaiv.org");

        claim.Type.Should().Be(ClaimTypes.Email);
        claim.ValueType.Should().Be(ClaimValueTypes.String);
        claim.Raw.Should().Be("info@qowaiv.org");
        claim.Value.Should().Be(EmailAddress.Parse("info@qowaiv.org"));
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void Locality()
    {
        var claim = new LocalityClaim("en-US");

        claim.Type.Should().Be("locale");
        claim.ValueType.Should().Be(ClaimValueTypes.String);
        claim.Raw.Should().Be("en-US");
        claim.Value.Name.Should().Be("en-US");
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void Postal_code()
    {
        var claim = new PostalCodeClaim("H0H0H0");

        claim.Type.Should().Be(ClaimTypes.PostalCode);
        claim.ValueType.Should().Be(ClaimValueTypes.String);
        claim.Raw.Should().Be("H0H0H0");
        claim.Value.Should().Be(PostalCode.Parse("H0H0H0"));
        claim.HasValue.Should().BeTrue();
    }
}

public class Converts_from_value
{
    [Test]
    public void Country()
    {
        var claim = new CountryClaim(Qowaiv.Globalization.Country.NL);

        claim.Raw.Should().Be(Qowaiv.Globalization.Country.NL.ToString());
        claim.Value.Should().Be(Qowaiv.Globalization.Country.NL);
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void Date_of_birth()
    {
        var date = new Date(1942, 11, 27);
        var claim = new DateOfBirthClaim(date);

        claim.Raw.Should().Be("1942-11-27");
        claim.Value.Should().Be(date);
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void Email()
    {
        var email = EmailAddress.Parse("info@qowaiv.org");
        var claim = new EmailClaim(email);

        claim.Raw.Should().Be(email.ToString());
        claim.Value.Should().Be(email);
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void Locality()
    {
        var culture = new CultureInfo("en-US");
        var claim = new LocalityClaim(culture);

        claim.Raw.Should().Be(culture.ToString());
        claim.Value.Name.Should().Be("en-US");
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void Postal_code()
    {
        var postalCode = PostalCode.Parse("H0H0H0");
        var claim = new PostalCodeClaim(postalCode);

        claim.Raw.Should().Be(postalCode.ToString());
        claim.Value.Should().Be(postalCode);
        claim.HasValue.Should().BeTrue();
    }
}

public class Has_no_value_for
{
    [Test]
    [Arguments("")]
    [Arguments("?")]
    public void not_known_country_from_value(Country country)
        => new CountryClaim(country).HasValue.Should().BeFalse();

    [Test]
    [Arguments("")]
    [Arguments("?")]

    public void unknown_country_from_raw(string raw)
        => new CountryClaim(raw).HasValue.Should().BeFalse();

    [Test]
    [Arguments("")]
    [Arguments("?")]
    public void not_known_email_address_from_value(EmailAddress email)
        => new EmailClaim(email).HasValue.Should().BeFalse();

    [Test]
    [Arguments("")]
    [Arguments("?")]
    public void not_known_email_address_from_raw(string raw)
        => new EmailClaim(raw).HasValue.Should().BeFalse();

    [Test]
    public void invalid_date_of_birth()
        => new DateOfBirthClaim("not a date").HasValue.Should().BeFalse();

    [Test]
    public void invalid_locality()
        => new LocalityClaim("not a culture!").HasValue.Should().BeFalse();

    [Test]
    public void unknown_postal_code()
        => new PostalCodeClaim("?").HasValue.Should().BeFalse();
}

public class Validates_custom_values
{
    [Test]
    public void on_initialization()
        => new ValidatedClaim("valid").HasValue.Should().BeTrue();

    [Test]
    public void on_conversion()
    {
        var claim = new ValidatedClaim("other");

        claim.HasValue.Should().BeFalse();
        claim.Value.Should().BeNull();
    }

    private sealed class ValidatedClaim(string value) : Claim<string>("validated", value)
    {
        protected override bool IsValid(string value) => value == "valid";
    }
}

public class Converts_by_claim_type
{
    private readonly ClaimConverter Converter = new ClaimConverter();

    [Test]
    public void Country()
    {
        Converter.Convert<CountryClaim>(new Claim(ClaimTypes.Country, "NL")).Should().NotBeNull();
        Converter.Convert<CountryClaim>(new Claim("country", "NL")).Should().NotBeNull();
    }

    [Test]
    public void Date_of_birth()
    {
        Converter.Convert<DateOfBirthClaim>(new Claim(ClaimTypes.DateOfBirth, "1942-11-27")).Should().NotBeNull();
        Converter.Convert<DateOfBirthClaim>(new Claim("birthdate", "1942-11-27")).Should().NotBeNull();
    }

    [Test]
    public void Email()
    {
        Converter.Convert<EmailClaim>(new Claim(ClaimTypes.Email, "info@qowaiv.org")).Should().NotBeNull();
        Converter.Convert<EmailClaim>(new Claim("email", "info@qowaiv.org")).Should().NotBeNull();
    }

    [Test]
    public void Locality()
        => Converter.Convert<LocalityClaim>(new Claim("locale", "en-US")).Should().NotBeNull();

    [Test]
    public void Postal_code()
    {
        Converter.Convert<PostalCodeClaim>(new Claim(ClaimTypes.PostalCode, "H0H0H0")).Should().NotBeNull();
        Converter.Convert<PostalCodeClaim>(new Claim("postal_code", "H0H0H0")).Should().NotBeNull();
    }

    [Test]
    public void unsupported_claim_type_returns_null()
        => Converter.Convert<EmailClaim>(new Claim("unsupported", "info@qowaiv.org")).Should().BeNull();
}

public class Discovers_converters
{
    [Test]
    public void Supports_registered_types_only()
    {
        var converter = new ClaimConverter();

        converter.Should().Contain(typeof(CountryClaim));
        converter.Should().NotContain(typeof(string));
        converter.Supports(typeof(CountryClaim)).Should().BeTrue();
        converter.Supports(typeof(string)).Should().BeFalse();
    }

    [Test]
    public void static_Convert_method_without_public_constructor()
    {
        var converter = new ClaimConverter();
        converter.Add(typeof(StaticConvertedClaim)).Should().BeTrue();
        StaticConvertedClaim.Convert(new Claim("static", "42")).Should().BeOfType<StaticConvertedClaim>();

        converter.Convert<StaticConvertedClaim>(new Claim("static", "42"))
            .Should().NotBeNull()
            .And.Subject.As<StaticConvertedClaim>().Value.Should().Be(42);
    }

    [Test]
    public void multiple_types_for_the_same_claim_type()
    {
        var converter = new ClaimConverter().AddRange(typeof(FirstClaim), typeof(SecondClaim));

        converter.Convert<FirstClaim>(new Claim("duplicate", "42")).Should().NotBeNull();
        converter.Convert<SecondClaim>(new Claim("duplicate", "42")).Should().NotBeNull();
    }

    [ClaimType("static")]
    public sealed class StaticConvertedClaim : Claim<int>
    {
        private StaticConvertedClaim(Claim claim) : base(claim) { }

        public static Claim Convert(Claim claim) => new StaticConvertedClaim(claim);
    }

    [ClaimType("duplicate")]
    private sealed class FirstClaim(Claim claim) : Claim<int>(claim) { }

    [ClaimType("duplicate")]
    private sealed class SecondClaim(Claim claim) : Claim<int>(claim) { }
}

#if NET48
public class On_net_standard
{
    [Test]
    public void JSON_value_type_falls_back_to_TryParse()
        => new ParsedClaim("42").Value.Should().Be(new Parsed(42));

    private sealed class ParsedClaim(string value) : Claim<Parsed>("json", value, JsonClaimValueTypes.Json);

    public readonly record struct Parsed(int Number)
    {
        public static bool TryParse(string value, IFormatProvider? provider, out Parsed result)
        {
            result = new(int.Parse(value, provider));
            return true;
        }
    }
}
#endif
