#if !NET48

using Qowaiv.Linq;
using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.JSON_claim_specs;

public class Json
{
    [Test]
    public void CanConvert()
        => new JsonBasedClaim("""{"Name": "Jimi", "DateOfBirth": "1942-11-27"}""")
            .Should().BeEquivalentTo(new
            {
                Value = new Model("Jimi", new(1942, 11, 27)),
                HasValue = true,
            });

    [Test]
    public void CanConvert_array()
        => new JsonArrayClaim("[1, 2, 3]")
            .Should().BeEquivalentTo(new
            {
                Value = array(1, 2, 3),
                HasValue = true,
            });

    [Test]
    public void JsonNull_has_default_value()
        => new JsonNullClaim().HasValue.Should().BeTrue();

    [Test]
    public void invalid_JSON_has_no_value()
        => new JsonBasedClaim("{ invalid").HasValue.Should().BeFalse();

    private sealed class JsonBasedClaim(string value) : Claim<Model>("json_claim", value, JsonClaimValueTypes.Json);

    private sealed class JsonArrayClaim(string value) : Claim<int[]>("json_array", value, JsonClaimValueTypes.JsonArray);

    private sealed class JsonNullClaim() : Claim<string>("json_null", "null", JsonClaimValueTypes.JsonNull);

    internal sealed record Model(string Name, DateOnly DateOfBirth);
}

public class Json_value_types
{
    [Test]
    [Arguments(JsonClaimValueTypes.Json, "JSON")]
    [Arguments(JsonClaimValueTypes.JsonArray, "JSON_ARRAY")]
    [Arguments(JsonClaimValueTypes.JsonNull, "JSON_NULL")]
    public void constants(string actual, string expected) => actual.Should().Be(expected);
}
#endif
