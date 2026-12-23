using Qowaiv.Linq;
using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.ClaimExtensions_specs;

public class Queries
{
    [Test]
    public void Finds_of_type()
        => Identity.Claims.OfType<EmailClaim>().Select(c => c.Raw)
            .Should().BeEquivalentTo("first@qowaiv.org", "last@qowaiv.org");

    [Test]
    public void Finds_first()
        => Identity.Claims.FindFirst<EmailClaim>()!
            .Should().BeEquivalentTo(new
            {
                Raw = "first@qowaiv.org",
            });

    [Test]
    public void Finds_last()
        => Identity.Claims.FindLast<EmailClaim>()!
            .Should().BeEquivalentTo(new
            {
                Raw = "last@qowaiv.org",
            });

    [Test]
    public void Finds_non_compliant()
        => new Claim[] { new NonCompliantClaim(42) }
            .OfType<NonCompliantClaim>()
            .Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new
            {
                Raw = "42",
                Value = 42,
                HasValue = true,
            });

    [Test]
    public void FindFirst_missing_returns_null()
        => Identity.Claims.FindFirst<CountryClaim>().Should().BeNull();

    [Test]
    public void FindLast_missing_returns_null()
        => Identity.Claims.FindLast<CountryClaim>().Should().BeNull();

    private readonly ClaimsIdentity Identity = new(
    [
        new Claim("a", "first"),
        new Claim(ClaimTypes.Email, "first@qowaiv.org"),
        new Claim("b", "second"),
        new Claim(ClaimTypes.Email, "last@qowaiv.org"),
        new Claim("a", "first"),
    ]);

    internal sealed class NonCompliantClaim(int value) : Claim<int>("non-compliant", value.ToString());
}
