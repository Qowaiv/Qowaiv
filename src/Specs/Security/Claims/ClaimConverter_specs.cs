using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.ClaimConverter_specs;

public class Initializes
{
    [Test]
    [MethodDataSource(nameof(QowaivClaimTypes))]
    public void with_all_built_in_claim_types(Type claimType)
        => new ClaimConverter().Supports(claimType).Should().BeTrue();

    public static IEnumerable<Type> QowaivClaimTypes() => typeof(ClaimConverter)
        .Assembly
        .GetTypes()
        .Where(t => t.GetCustomAttributes<ClaimTypeAttribute>().Any());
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
        => new ClaimConverter().Add(typeof(MultiDecoratedClaim).Assembly).Supports(typeof(MultiDecoratedClaim)).Should().BeTrue();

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
        Converter.Convert<TypedClaim>(raw)
            .Should().NotBeNull()
            .And.Subject.Should().BeEquivalentTo(new
            {
                Raw = "42",
                Value = 42,
                ValueType = ClaimValueTypes.Integer,
                Issuer = "issuer",
                OriginalIssuer = "original",
            });
    }

    [Test]
    public void typed_claim_is_returned_as_is()
    {
        var typed = new TypedClaim(new Claim("typed", "42"));
        Converter.Convert<TypedClaim>(typed).Should().BeSameAs(typed);
    }

    [Test]
    public void null_claim_throws()
        => Converter.Invoking(converter => converter.Convert<TypedClaim>(null!))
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
        var converted = ClaimConverter.Global.Convert<EmailClaim>(new Claim(ClaimTypes.Email, "info@qowaiv.org"));
        converted.Should().BeOfType<EmailClaim>();
        converted.Value.Should().Be(EmailAddress.Parse("info@qowaiv.org"));
    }
}
