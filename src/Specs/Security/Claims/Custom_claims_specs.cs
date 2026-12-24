using Qowaiv.Linq;
using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.Custom_claims_specs;

public class Resolved_via_constructor
{
    [Test]
    public void converts_raw_claim()
        => array(new Claim("role-code", "42")).OfType<RoleCodeClaim>()
            .Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new
            {
                Raw = "42",
                Value = 42,
                HasValue = true,
            });

    [Test]
    public void converts_all_registered_claim_types()
        => array(new Claim("role-code", "42"), new Claim("role", "43")).OfType<RoleCodeClaim>()
            .Select(claim => claim.Value)
            .Should().BeEquivalentTo(array(42, 43));

    [Test]
    public void skips_unregistered_claim_types()
        => array(new Claim("ROLE-CODE", "42"), new Claim("other", "43"))
            .OfType<RoleCodeClaim>().Should().BeEmpty();

    [Test]
    public void yields_already_typed_claim()
        => array(new RoleCodeClaim(new Claim("other", "42"))).OfType<RoleCodeClaim>()
            .Should().ContainSingle()
            .Which.Raw.Should().Be("42");

    [ClaimType("role-code")]
    [ClaimType("role")]
    private sealed class RoleCodeClaim(Claim claim) : Claim<int>(claim);
}

public class Resolved_via_static_convert
{
    [Test]
    public void uses_convert_instead_of_constructor()
        => array(new Claim("custom:tag", "ignored")).OfType<TagClaim>()
            .Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new
            {
                Raw = "ignored",
                Value = 42,
                HasValue = true,
            });

    [Test]
    public void skips_unregistered_claim_type()
        => array(new Claim("custom:tag", "42"), new Claim("CUSTOM:TAG", "43"))
            .OfType<TagClaim>().Select(claim => claim.Value)
            .Should().BeEquivalentTo(array(42));

    [ClaimType("custom:tag")]
    internal sealed class TagClaim : Claim<int>
    {
        public TagClaim(Claim claim) : base(claim) => Value = 0;

        public static Claim Convert(Claim claim) => new TagClaim(claim) { Value = 42 };
    }
}

public class Not_resolved
{
    [Test]
    public void without_conversion_capability()
        => array(new Claim("unconvertible", "42"), new UnconvertibleClaim("unconvertible", "42"))
            .OfType<UnconvertibleClaim>()
            .Should().ContainSingle()
            .Which.Raw.Should().Be("42");

    [Test]
    public void abstract_claim_with_claim_type()
        => array(new Claim("abstract", "42")).OfType<AbstractClaim>().Should().BeEmpty();

    [ClaimType("unconvertible")]
    private sealed class UnconvertibleClaim(string type, string raw) : Claim<int>(type, raw);

    [ClaimType("abstract")]
    private abstract class AbstractClaim(Claim claim) : Claim<int>(claim);
}
