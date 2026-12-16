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
}
