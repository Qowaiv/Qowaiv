using Qowaiv.Linq;
using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.Claims_specs;

public class Country_claim
{
    public class Can_be_resolved_from
    {
        [Test]
        [Arguments("country")]
        [Arguments(ClaimTypes.Country)]
        public void claim_type(string type) => new CountryClaim(type, "NL")
            .Should().BeEquivalentTo(new
            {
                Type = type,
                ValueType = ClaimValueTypes.String,
                Raw = "NL",
                Value = Country.NL,
                HasValue = true,
            });

        [Test]
        public void raw() => new CountryClaim("country", "NL")
            .Should().BeEquivalentTo(new
            {
                Type = "country",
                ValueType = ClaimValueTypes.String,
                Raw = "NL",
                Value = Country.NL,
                HasValue = true,
            });

        [Test]
        public void valid_value() => new CountryClaim("country", Country.NL)
            .Should().BeEquivalentTo(new
            {
                Type = "country",
                ValueType = ClaimValueTypes.String,
                Raw = "NL",
                Value = Country.NL,
                HasValue = true,
            });

        [Test]
        public void system_security_claims_claim()
            => array(new Claim(ClaimTypes.Country, "VA")).OfType<CountryClaim>().Single()
            .Value.Should().Be(Svo.Country);
    }

    public class can_not_be_resolved_from
    {
        [Test]
        public void not_supported_claim_type()
            => "some-other-claim-type".Invoking(type => new CountryClaim(type, "NL"))
            .Should().Throw<ArgumentOutOfRangeException>();

        [Test]
        public void invalid_raw() => new CountryClaim("country", "?")
            .Should().BeEquivalentTo(new
            {
                Type = "country",
                ValueType = ClaimValueTypes.String,
                Raw = "?",
                Value = Country.Empty,
                HasValue = false,
            });

        [Test]
        public void invalid_value()
            => new CountryClaim("country", Country.Empty).HasValue.Should().BeFalse();
    }
}

public class Date_of_birth_claim
{
    public class Can_be_resolved_from
    {
        [Test]
        [Arguments("birthdate")]
        [Arguments(ClaimTypes.DateOfBirth)]
        public void claim_type(string type) => new DateOfBirthClaim(type, "1942-11-27")
            .Should().BeEquivalentTo(new
            {
                Type = type,
                ValueType = ClaimValueTypes.Date,
                Raw = "1942-11-27",
                Value = new Date(1942, 11, 27),
                HasValue = true,
            });

        [Test]
        public void raw() => new DateOfBirthClaim("birthdate", "1942-11-27")
            .Should().BeEquivalentTo(new
            {
                Type = "birthdate",
                ValueType = ClaimValueTypes.Date,
                Raw = "1942-11-27",
                Value = new Date(1942, 11, 27),
                HasValue = true,
            });

        [Test]
        public void valid_value() => new DateOfBirthClaim("birthdate", new Date(1942, 11, 27))
            .Should().BeEquivalentTo(new
            {
                Type = "birthdate",
                ValueType = ClaimValueTypes.Date,
                Raw = "1942-11-27",
                Value = new Date(1942, 11, 27),
                HasValue = true,
            });

        [Test]
        public void system_security_claims_claim()
            => array(new Claim(ClaimTypes.DateOfBirth, "1942-11-27")).OfType<DateOfBirthClaim>().Single()
            .Value.Should().Be(new Date(1942, 11, 27));
    }

    public class can_not_be_resolved_from
    {
        [Test]
        public void not_supported_claim_type()
            => "some-other-claim-type".Invoking(type => new DateOfBirthClaim(type, Svo.Date))
            .Should().Throw<ArgumentOutOfRangeException>();

        [Test]
        public void invalid_raw()
            => new DateOfBirthClaim("birthdate", "not a date").HasValue.Should().BeFalse();
    }
}

public class Email_claim
{
    public class Can_be_resolved_from
    {
        [Test]
        [Arguments("email")]
        [Arguments(ClaimTypes.Email)]
        public void claim_type(string type) => new EmailClaim(type, "info@qowaiv.org")
            .Should().BeEquivalentTo(new
            {
                Type = type,
                ValueType = ClaimValueTypes.String,
                Raw = "info@qowaiv.org",
                Value = Svo.EmailAddress,
                HasValue = true,
            });

        [Test]
        public void raw() => new EmailClaim("email", "info@qowaiv.org")
            .Should().BeEquivalentTo(new
            {
                Type = "email",
                ValueType = ClaimValueTypes.String,
                Raw = "info@qowaiv.org",
                Value = Svo.EmailAddress,
                HasValue = true,
            });

        [Test]
        public void valid_value() => new EmailClaim("email", Svo.EmailAddress)
            .Should().BeEquivalentTo(new
            {
                Type = "email",
                ValueType = ClaimValueTypes.String,
                Raw = Svo.EmailAddress.ToString(),
                Value = Svo.EmailAddress,
                HasValue = true,
            });

        [Test]
        public void system_security_claims_claim()
            => array(new Claim(ClaimTypes.Email, "info@qowaiv.org")).OfType<EmailClaim>().Single()
            .Value.Should().Be(Svo.EmailAddress);
    }

    public class can_not_be_resolved_from
    {
        [Test]
        public void not_supported_claim_type()
           => "some-other-claim-type".Invoking(type => new EmailClaim(type, Svo.EmailAddress))
           .Should().Throw<ArgumentOutOfRangeException>();

        [Test]
        public void invalid_raw()
            => new EmailClaim("email", "not an email").HasValue.Should().BeFalse();

        [Test]
        public void invalid_value()
            => new EmailClaim("email", EmailAddress.Empty).HasValue.Should().BeFalse();
    }
}

public class Locality_claim
{
    public class Can_be_resolved_from
    {
        [Test]
        public void raw() => new LocalityClaim("en-US")
            .Should().BeEquivalentTo(new
            {
                Type = "locale",
                ValueType = ClaimValueTypes.String,
                Raw = "en-US",
                Value = new { Name = "en-US" },
                HasValue = true,
            });

        [Test]
        public void valid_value() => new LocalityClaim(TestCultures.es_EC)
            .Should().BeEquivalentTo(new
            {
                Raw = "es-EC",
                Value = new { Name = "es-EC" },
                HasValue = true,
            });

        [Test]
        public void system_security_claims_claim()
            => array(new Claim("locale", "en-US")).OfType<LocalityClaim>().Single()
            .Value.Name.Should().Be("en-US");
    }

    public class can_not_be_resolved_from
    {
        [Test]
        public void invalid_raw()
            => new LocalityClaim("not a culture!").HasValue.Should().BeFalse();
    }
}

public class Postal_code_claim
{
    public class Can_be_resolved_from
    {
        [Test]
        [Arguments("postal_code")]
        [Arguments(ClaimTypes.PostalCode)]
        public void claim_type(string type) => new PostalCodeClaim(type, "H0H0H0")
            .Should().BeEquivalentTo(new
            {
                Type = type,
                ValueType = ClaimValueTypes.String,
                Raw = "H0H0H0",
                Value = Svo.PostalCode,
                HasValue = true,
            });

        [Test]
        public void raw()
            => new PostalCodeClaim("postal_code", "H0H0H0")
            .Should().BeEquivalentTo(new
            {
                Type = "postal_code",
                ValueType = ClaimValueTypes.String,
                Raw = "H0H0H0",
                Value = Svo.PostalCode,
                HasValue = true,
            });

        [Test]
        public void valid_value()
            => new PostalCodeClaim("postal_code", Svo.PostalCode)
            .Should().BeEquivalentTo(new
            {
                Type = "postal_code",
                ValueType = ClaimValueTypes.String,
                Raw = "H0H0H0",
                Value = Svo.PostalCode,
                HasValue = true,
            });

        [Test]
        public void system_security_claims_claim()
            => array(new Claim(ClaimTypes.PostalCode, "H0H0H0")).OfType<PostalCodeClaim>().Single()
            .Value.Should().Be(Svo.PostalCode);
    }

    public class can_not_be_resolved_from
    {
        [Test]
        public void not_supported_claim_type()
         => "some-other-claim-type".Invoking(type => new PostalCodeClaim(type, Svo.PostalCode))
         .Should().Throw<ArgumentOutOfRangeException>();


        [Test]
        public void invalid_raw()
            => new PostalCodeClaim("postal_code", "?").HasValue.Should().BeFalse();

        [Test]
        public void invalid_value()
            => new PostalCodeClaim("postal_code", PostalCode.Empty).HasValue.Should().BeFalse();
    }
}
