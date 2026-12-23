using Qowaiv.Globalization;
using Qowaiv.Linq;
using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.Claims_specs;

public class Country
{
    public class Can_be_resolved_from
    {
        [Test]
        public void raw()
            => new CountryClaim("NL")
            .Should().BeEquivalentTo(new
            {
                Type = ClaimTypes.Country,
                ValueType = ClaimValueTypes.String,
                Raw = "NL",
                Value = Qowaiv.Globalization.Country.NL,
                HasValue = true,
            });

        [Test]
        public void valid_value()
            => new CountryClaim(Qowaiv.Globalization.Country.NL)
           .Should().BeEquivalentTo(new
           {
               Raw = "NL",
               Value = Qowaiv.Globalization.Country.NL,
               HasValue = true,
           });

        [Test]
        public void system_security_claims_claim()
            => array(new Claim("country", "VA")).OfType<CountryClaim>().Single()
            .Value.Should().Be(Svo.Country);
    }

    public class can_not_resolved_from
    {
        [Test]
        public void invalid_raw()
            => new CountryClaim("?")
                .Should().BeEquivalentTo(new
                {
                    Raw = "?",
                    Value = Qowaiv.Globalization.Country.Empty,
                    HasValue = false,
                });

        [Test]
        public void invalid_value()
            => new CountryClaim(Qowaiv.Globalization.Country.Empty).HasValue.Should().BeFalse();
    }    
}

public class DateOfBirth
{
    [Test]
    public void valid_raw()
        => new DateOfBirthClaim("1942-11-27")
            .Should().BeEquivalentTo(new
            {
                Type = ClaimTypes.DateOfBirth,
                ValueType = ClaimValueTypes.Date,
                Raw = "1942-11-27",
                Value = new Date(1942, 11, 27),
                HasValue = true,
            });

    [Test]
    public void invalid_raw()
        => new DateOfBirthClaim("not a date").HasValue.Should().BeFalse();

    [Test]
    public void valid_value()
    {
        var date = new Date(1942, 11, 27);

        new DateOfBirthClaim(date)
            .Should().BeEquivalentTo(new
            {
                Raw = "1942-11-27",
                Value = date,
                HasValue = true,
            });
    }
}

public class Email
{
    [Test]
    public void valid_raw()
        => new EmailClaim("info@qowaiv.org")
            .Should().BeEquivalentTo(new
            {
                Type = ClaimTypes.Email,
                ValueType = ClaimValueTypes.String,
                Raw = "info@qowaiv.org",
                Value = EmailAddress.Parse("info@qowaiv.org"),
                HasValue = true,
            });

    [Test]
    public void invalid_raw()
        => new EmailClaim("not an email").HasValue.Should().BeFalse();

    [Test]
    public void valid_value()
    {
        var email = EmailAddress.Parse("info@qowaiv.org");

        new EmailClaim(email)
            .Should().BeEquivalentTo(new
            {
                Raw = email.ToString(),
                Value = email,
                HasValue = true,
            });
    }

    [Test]
    public void invalid_value()
        => new EmailClaim(EmailAddress.Empty).HasValue.Should().BeFalse();
}

public class Locality
{
    [Test]
    public void valid_raw()
        => new LocalityClaim("en-US")
            .Should().BeEquivalentTo(new
            {
                Type = "locale",
                ValueType = ClaimValueTypes.String,
                Raw = "en-US",
                Value = new { Name = "en-US" },
                HasValue = true,
            });

    [Test]
    public void invalid_raw()
        => new LocalityClaim("not a culture!").HasValue.Should().BeFalse();

    [Test]
    public void valid_value()
    {
        var culture = new CultureInfo("en-US");

        new LocalityClaim(culture)
            .Should().BeEquivalentTo(new
            {
                Raw = culture.ToString(),
                Value = new { Name = "en-US" },
                HasValue = true,
            });
    }
}

public class PostalCode
{
    [Test]
    public void valid_raw()
        => new PostalCodeClaim("H0H0H0")
            .Should().BeEquivalentTo(new
            {
                Type = ClaimTypes.PostalCode,
                ValueType = ClaimValueTypes.String,
                Raw = "H0H0H0",
                Value = Qowaiv.PostalCode.Parse("H0H0H0"),
                HasValue = true,
            });

    [Test]
    public void invalid_raw()
        => new PostalCodeClaim("?").HasValue.Should().BeFalse();

    [Test]
    public void valid_value()
    {
        var postalCode = Qowaiv.PostalCode.Parse("H0H0H0");

        new PostalCodeClaim(postalCode)
            .Should().BeEquivalentTo(new
            {
                Raw = postalCode.ToString(),
                Value = postalCode,
                HasValue = true,
            });
    }

    [Test]
    public void invalid_value()
        => new PostalCodeClaim(Qowaiv.PostalCode.Empty).HasValue.Should().BeFalse();
}

public class OfType_conversion
{
    [Test]
    public void Converts_all_built_in_claim_types()
    {
        Claim[] claims =
        [
            new(ClaimTypes.Country, "NL"),
            new(ClaimTypes.DateOfBirth, "1942-11-27"),
            new(ClaimTypes.Email, "info@qowaiv.org"),
            new("locale", "en-US"),
            new(ClaimTypes.PostalCode, "H0H0H0"),
        ];

        claims.OfType<CountryClaim>().Should().ContainSingle().Which.Value.Should().Be(Qowaiv.Globalization.Country.NL);
        claims.OfType<DateOfBirthClaim>().Should().ContainSingle().Which.Value.Should().Be(new Date(1942, 11, 27));
        claims.OfType<EmailClaim>().Should().ContainSingle().Which.Value.Should().Be(EmailAddress.Parse("info@qowaiv.org"));
        claims.OfType<LocalityClaim>().Should().ContainSingle().Which.Value.Name.Should().Be("en-US");
        claims.OfType<PostalCodeClaim>().Should().ContainSingle().Which.Value.Should().Be(Qowaiv.PostalCode.Parse("H0H0H0"));
    }
}

#if !NET48
public class Json
{
    [Test]
    public void CanConvert()
        => new JsonBasedClaim("""{"Name": "Jimi", "DateOfBirth": "1942-11-27"}""")
            .Should().BeEquivalentTo(new
            {
                Value = new Model("Jimi", new(1942, 11, 27)),
                HasValue = true,
            });

    [Test]
    public void CanConvert_array()
        => new JsonArrayClaim("[1, 2, 3]")
            .Should().BeEquivalentTo(new
            {
                Value = new[] { 1, 2, 3 },
                HasValue = true,
            });

    [Test]
    public void JsonNull_has_default_value()
        => new JsonNullClaim().HasValue.Should().BeTrue();

    [Test]
    public void invalid_JSON_has_no_value()
        => new JsonBasedClaim("{ invalid").HasValue.Should().BeFalse();

    private sealed class JsonBasedClaim(string value) : Claim<Model>("json_claim", value, JsonClaimValueTypes.Json);

    private sealed class JsonArrayClaim(string value) : Claim<int[]>("json_array", value, JsonClaimValueTypes.JsonArray);

    private sealed class JsonNullClaim() : Claim<string>("json_null", "null", JsonClaimValueTypes.JsonNull);

    internal sealed record Model(string Name, DateOnly DateOfBirth);
}

public class Json_value_types
{
    [Test]
    [Arguments(JsonClaimValueTypes.Json, "JSON")]
    [Arguments(JsonClaimValueTypes.JsonArray, "JSON_ARRAY")]
    [Arguments(JsonClaimValueTypes.JsonNull, "JSON_NULL")]
    public void constants(string actual, string expected) => actual.Should().Be(expected);
}
#endif
