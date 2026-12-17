using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.Claim_specs;

public class Initializes
{
    [Test]
    public void with_raw_value_and_defaults()
    {
        var claim = new StringClaim("type", "42");

        claim.Type.Should().Be("type");
        claim.Raw.Should().Be("42");
        claim.Value.Should().Be("42");
        claim.ValueType.Should().Be(ClaimValueTypes.String);
        claim.Issuer.Should().Be(ClaimsIdentity.DefaultIssuer);
        claim.OriginalIssuer.Should().Be(ClaimsIdentity.DefaultIssuer);
        claim.Subject.Should().BeNull();
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void with_explicit_value_type()
        => new StringClaim("type", "42", ClaimValueTypes.Integer).ValueType
            .Should().Be(ClaimValueTypes.Integer);

    [Test]
    public void with_explicit_issuer()
    {
        var claim = new StringClaim("type", "42", ClaimValueTypes.String, "issuer");
        claim.Issuer.Should().Be("issuer");
        claim.OriginalIssuer.Should().Be("issuer");
    }

    [Test]
    public void with_explicit_original_issuer()
    {
        var claim = new StringClaim("type", "42", ClaimValueTypes.String, "issuer", "original");
        claim.Issuer.Should().Be("issuer");
        claim.OriginalIssuer.Should().Be("original");
    }

    [Test]
    public void from_claim_preserves_metadata()
    {
        var source = new Claim("type", "42", ClaimValueTypes.Integer, "issuer", "original");
        var claim = new StringClaim(source);

        claim.Type.Should().Be("type");
        claim.Raw.Should().Be("42");
        claim.Value.Should().Be("42");
        claim.ValueType.Should().Be(ClaimValueTypes.Integer);
        claim.Issuer.Should().Be("issuer");
        claim.OriginalIssuer.Should().Be("original");
    }

    [Test]
    public void from_null_claim_throws()
        => FluentActions.Invoking(() => new StringClaim(null!))
            .Should().Throw<ArgumentNullException>();

    private sealed class StringClaim : Claim<string>
    {
        public StringClaim(string type, string value) : base(type, value) { }
        public StringClaim(string type, string value, string? valueType) : base(type, value, valueType) { }
        public StringClaim(string type, string value, string? valueType, string? issuer) : base(type, value, valueType, issuer) { }
        public StringClaim(string type, string value, string? valueType, string? issuer, string? originalIssuer) : base(type, value, valueType, issuer, originalIssuer) { }
        public StringClaim(Claim claim) : base(claim) { }
    }
}

public class Typed
{
    public class String
    {
        [Test]
        public void Has_no_value_for_string_empty()
            => new StringClaim(string.Empty).HasValue.Should().BeFalse();

        private sealed class StringClaim : Claim<string>
        {
            public StringClaim(string value) : base("string_type", value)
                => Value = value;
        }
    }

}

public class With_logic
{
    private static int Calls { get; set; }

    [Test]
    public void Deconstructs_type_and_value()
    {
        var (type, value) = new StringClaim("type", "42");
        type.Should().Be("type");
        value.Should().Be("42");
    }

    [Test]
    public void HasValue_true_for_convertible_value()
        => new StringClaim("type", "42").HasValue.Should().BeTrue();

    [Test]
    public void HasValue_false_for_inconvertible_value()
    {
        var claim = new NumberClaim("not a number");
        claim.HasValue.Should().BeFalse();
        claim.Value.Should().Be(0);
    }

    [Test]
    public void caches_converted_value()
    {
        var claim = new IncrementingClaim("42");
        claim.Value.Should().Be(43);
        claim.Value.Should().Be(43);
        Calls.Should().Be(1);
    }

    private sealed class StringClaim(string type, string value) : Claim<string>(type, value);

    private sealed class NumberClaim(string value) : Claim<int>("number", value);

    private sealed class IncrementingClaim(string value) : Claim<int>("incrementing", value)
    {
        protected override bool TryConvert(out int value)
        {
            Calls++;
            value = int.Parse(Raw) + 1;
            return true;
        }
    }
}

public class Converts_via
{
    [Test]
    public void string_value()
        => new StringClaim("""{"nested": 42}""").Value.Should().Be("""{"nested": 42}""");

    [Test]
    public void TryParse_with_format_provider()
    {
        using var scope = new CultureInfoScope(TestCultures.nl_NL);
        new ParsedClaim("1.5").Value.Number.Should().Be(1.5m);
    }

    [Test]
    [SuppressMessage("Major Code Smell", "S1075:URIs should not be hardcoded", Justification = "Test data.")]
    public void TypeConverter()
        => new UriClaim("https://qowaiv.org/path").Value.Should().Be(new Uri("https://qowaiv.org/path"));

    private sealed class StringClaim(string value) : Claim<string>("string", value);

    private sealed class ParsedClaim(string value) : Claim<Parsed>("parsed", value);

    private sealed class UriClaim(string value) : Claim<Uri>("uri", value);

    private readonly record struct Parsed(decimal Number)
    {
        [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = "Invoked via reflection.")]
        public static bool TryParse(string text, out Parsed result)
        {
            _ = text;
            result = new(-1);
            return true;
        }

        [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = "Invoked via reflection.")]
        public static bool TryParse(string value, IFormatProvider? formatProvider, out Parsed result)
        {
            if (decimal.TryParse(value, NumberStyles.Number, formatProvider, out var number))
            {
                result = new(number);
                return true;
            }
            result = default;
            return false;
        }
    }
}
