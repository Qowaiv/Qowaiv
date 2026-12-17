using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.ClaimConverter_specs;

public class Initializes
{
    [Test]
    [MethodDataSource(nameof(QowaivClaimTypes))]
    public void with_all_built_in_claim_types(string claimType)
        => new ClaimConverter().Supports(claimType).Should().BeTrue();

    public static IEnumerable<string> QowaivClaimTypes() => typeof(ClaimCollection)
        .Assembly
        .GetTypes()
        .SelectMany(t => t.GetCustomAttributes<ClaimTypeAttribute>(false))
        .Select(a => a.Type);
}

public class Adds
{
    [Test]
    [Arguments(typeof(object), "Does not inherit from Claim")]
    [Arguments(typeof(AbstractClaim), "Is abstract")]
    [Arguments(typeof(SimpleClaim), "Lacks constructor accepting Claim")]
    [Arguments(typeof(NotDecoratedClaim), "Lacks [ClaimType] attribute")]
    public void Not(Type type, string because)
        => new ClaimConverter().Add(type).Should().BeFalse(because);

    [Test]
    public void Decorated_claim() => new ClaimConverter().Add(typeof(DecoratedClaim)).Should().BeTrue();

    [Test]
    public void Types_from_assembly()
        => new ClaimConverter().Add(typeof(MultiDecoratedClaim).Assembly).Supports("type1").Should().BeTrue();

    [Test]
    public void Null_type_throws()
        => new ClaimConverter().Invoking(converter => converter.Add((Type)null!))
            .Should().Throw<ArgumentNullException>();

    private abstract class AbstractClaim() : Claim("abstract", "42") { }
    private sealed class SimpleClaim() : Claim("simple", "42") { }
    private sealed class NotDecoratedClaim(Claim claim) : Claim<int>(claim) { }

    [ClaimType("type")]
    private sealed class DecoratedClaim(Claim claim) : Claim<int>(claim) { }

    [ClaimType("type1")]
    [ClaimType("type2")]
    [ClaimType("type3")]
    private sealed class MultiDecoratedClaim(Claim claim) : Claim<int>(claim) { }
}

public class Converts
{
    private readonly ClaimConverter Converter = new ClaimConverter().AddRange(typeof(TypedClaim));

    [Test]
    public void raw_claim_to_typed_claim()
    {
        var raw = new Claim("typed", "42", ClaimValueTypes.Integer, "issuer", "original");
        var converted = Converter.Convert(raw);

        converted.Should().BeOfType<TypedClaim>();

        var typed = (TypedClaim)converted;
        typed.Raw.Should().Be("42");
        typed.Value.Should().Be(42);
        typed.ValueType.Should().Be(ClaimValueTypes.Integer);
        typed.Issuer.Should().Be("issuer");
        typed.OriginalIssuer.Should().Be("original");
    }

    [Test]
    public void typed_claim_is_returned_as_is()
    {
        var typed = new TypedClaim(new Claim("typed", "42"));
        Converter.Convert(typed).Should().BeSameAs(typed);
    }

    [Test]
    public void unmapped_claim_is_returned_as_is()
    {
        var raw = new Claim("unknown", "42");
        Converter.Convert(raw).Should().BeSameAs(raw);
    }

    [Test]
    public void null_claim_throws()
        => Converter.Invoking(converter => converter.Convert(null!))
            .Should().Throw<ArgumentNullException>();

    [ClaimType("typed")]
    private sealed class TypedClaim(Claim claim) : Claim<int>(claim)
    {
        protected override bool TryConvert(out int value) => int.TryParse(Raw, out value);
    }
}

public class Global
{
    [Test]
    public void converts_standard_email_claim()
    {
        var converted = ClaimConverter.Global.Convert(new Claim(ClaimTypes.Email, "info@qowaiv.org"));
        converted.Should().BeOfType<EmailClaim>();
        ((EmailClaim)converted).Value.Should().Be(EmailAddress.Parse("info@qowaiv.org"));
    }

    [Test]
    public void converts_short_email_claim()
        => ClaimConverter.Global.Convert(new Claim("email", "info@qowaiv.org")).Should().BeOfType<EmailClaim>();

    //[Test]
    //public void contains_all_built_in_claim_types()
    //    => ClaimConverter.Global.Should().BeEquivalentTo(
    //    [
    //        typeof(CountryClaim),
    //        typeof(DateOfBirthClaim),
    //        typeof(EmailClaim),
    //        typeof(LocalityClaim),
    //        typeof(PostalCodeClaim),
    //    ]);
}
