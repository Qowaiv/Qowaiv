using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.ClaimTypeAttribute_specs;

public class Metadata
{
    [Test]
    public void Type_reflects_constructor_argument()
        => typeof(DecoratedClaim).GetCustomAttributes<ClaimTypeAttribute>().Single().Type
            .Should().Be("claim:type");

    [Test]
    public void allows_multiple()
        => typeof(MultiDecoratedClaim).GetCustomAttributes<ClaimTypeAttribute>()
            .Select(attribute => attribute.Type)
            .Should().BeEquivalentTo("one", "two", "three");

    [Test]
    public void applies_to_classes_only()
        => typeof(ClaimTypeAttribute).GetCustomAttributes<AttributeUsageAttribute>().Single().ValidOn
            .Should().Be(AttributeTargets.Class);

    [Test]
    public void allows_multiple_per_class()
        => typeof(ClaimTypeAttribute).GetCustomAttributes<AttributeUsageAttribute>().Single().AllowMultiple
            .Should().BeTrue();

    [ClaimType("claim:type")]
    private sealed class DecoratedClaim(Claim claim) : Claim<int>(claim) { }

    [ClaimType("one")]
    [ClaimType("two")]
    [ClaimType("three")]
    private sealed class MultiDecoratedClaim(Claim claim) : Claim<int>(claim) { }
}
