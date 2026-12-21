using Qowaiv.Linq;
using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.ClaimExtensions_specs;

public class Queries
{
    public readonly ClaimsIdentity Identity = new(
    [
        new Claim("a", "first"),
        new Claim(ClaimTypes.Email, "first@qowaiv.org"),
        new Claim("b", "second"),
        new Claim(ClaimTypes.Email, "last@qowaiv.org"),
        new Claim("a", "first"),
    ]);

    [Test]
    public void Finds_first()
        => Identity.Claims.FindFirst<EmailClaim>()!.Raw.Should().Be("first@qowaiv.org");

    [Test]
    public void Finds_last()
        => Identity.Claims.FindLast<EmailClaim>()!.Raw.Should().Be("last@qowaiv.org");

    [Test]
    public void Finds_of_type()
        => Identity.Claims.OfType<EmailClaim>().Select(c => c.Raw)
        .Should().BeEquivalentTo("first@qowaiv.org", "last@qowaiv.org");

    [Test]
    public void Finds_first_with_null_converter()
        => Identity.Claims.FindFirst<EmailClaim>(null)!.Raw.Should().Be("first@qowaiv.org");

    [Test]
    public void Finds_last_with_null_converter()
        => Identity.Claims.FindLast<EmailClaim>(null)!.Raw.Should().Be("last@qowaiv.org");
}

public class With_converter
{
    private readonly Claim[] Claims =
    [
        new("custom", "42"),
        new("custom", "43"),
    ];

    [Test]
    public void OfType_uses_the_explicit_converter()
    {
        var converter = new ClaimConverter().AddRange(typeof(CustomClaim));

        Claims.OfType<CustomClaim>(converter).Select(c => c.Value)
            .Should().Equal(42, 43);
    }

    [Test]
    public void FindFirst_uses_the_explicit_converter()
        => Claims.FindFirst<CustomClaim>(new ClaimConverter().AddRange(typeof(CustomClaim)))!.Value
            .Should().Be(42);

    [Test]
    public void FindLast_uses_the_explicit_converter()
        => Claims.FindLast<CustomClaim>(new ClaimConverter().AddRange(typeof(CustomClaim)))!.Value
            .Should().Be(43);

    [ClaimType("custom")]
    private sealed class CustomClaim(Claim claim) : Claim<int>(claim) { }
}
