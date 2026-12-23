using Qowaiv.Linq;
using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.Claims_specs;

public class Country_claim
{
    public class Can_be_resolved_from
    {
        [Test]
        public void raw() => new CountryClaim("NL")
            .Should().BeEquivalentTo(new
            {
                Type = ClaimTypes.Country,
                ValueType = ClaimValueTypes.String,
                Raw = "NL",
                Value = Country.NL,
                HasValue = true,
            });

        [Test]
        public void valid_value() => new CountryClaim(Country.NL)
            .Should().BeEquivalentTo(new
            {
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
        public void invalid_raw() => new CountryClaim("?")
            .Should().BeEquivalentTo(new
            {
                Raw = "?",
                Value = Country.Empty,
                HasValue = false,
            });

        [Test]
        public void invalid_value()
            => new CountryClaim(Country.Empty).HasValue.Should().BeFalse();
    }
}

public class Date_of_birth_claim
{
    public class Can_be_resolved_from
    {
        [Test]
        public void raw() => new DateOfBirthClaim("1942-11-27")
            .Should().BeEquivalentTo(new
            {
                Type = ClaimTypes.DateOfBirth,
                ValueType = ClaimValueTypes.Date,
                Raw = "1942-11-27",
                Value = new Date(1942, 11, 27),
                HasValue = true,
            });

        [Test]
        public void valid_value() => new DateOfBirthClaim(new Date(1942, 11, 27))
            .Should().BeEquivalentTo(new
            {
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
        public void invalid_raw()
            => new DateOfBirthClaim("not a date").HasValue.Should().BeFalse();
    }
}

public class Email_claim
{
    public class Can_be_resolved_from
    {
        [Test]
        public void raw() => new EmailClaim("info@qowaiv.org")
            .Should().BeEquivalentTo(new
            {
                Type = ClaimTypes.Email,
                ValueType = ClaimValueTypes.String,
                Raw = "info@qowaiv.org",
                Value = Svo.EmailAddress,
                HasValue = true,
            });

        [Test]
        public void valid_value() => new EmailClaim(Svo.EmailAddress)
            .Should().BeEquivalentTo(new
            {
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
        public void invalid_raw()
            => new EmailClaim("not an email").HasValue.Should().BeFalse();

        [Test]
        public void invalid_value()
            => new EmailClaim(EmailAddress.Empty).HasValue.Should().BeFalse();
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
        public void raw()
            => new PostalCodeClaim("H0H0H0")
            .Should().BeEquivalentTo(new
            {
                Type = ClaimTypes.PostalCode,
                ValueType = ClaimValueTypes.String,
                Raw = "H0H0H0",
                Value = Svo.PostalCode,
                HasValue = true,
            });

        [Test]
        public void valid_value()
            => new PostalCodeClaim(Svo.PostalCode)
            .Should().BeEquivalentTo(new
            {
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
        public void invalid_raw()
            => new PostalCodeClaim("?").HasValue.Should().BeFalse();

        [Test]
        public void invalid_value()
            => new PostalCodeClaim(PostalCode.Empty).HasValue.Should().BeFalse();
    }
}
