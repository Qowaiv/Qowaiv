using Qowaiv.Security.Claims;
using System.Collections.Immutable;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Security.Claims.Claims_specs;

public class Initializes
{
    [Test]
    public void available_converters()
    {
        var converted = ClaimConverter.Global.Convert(new Claim("email", "info@qowaiv.org"));

        converted.Should().BeOfType<EmailClaim>();
        ((EmailClaim)converted).Value.Should().Be(EmailAddress.Parse("info@qowaiv.org"));
    }

    [Test]
    public void unknown_claim_stays_raw()
        => ClaimConverter.Global.Convert(new Claim("unknown", "42")).Should().BeOfType<Claim>();
}

#if !NET48

public class Json
{
    [Test]
    public void CanConvert()
    {
        var claim = new JsonBasedClaim("""{"Name": "Jimi", "DateOfBirth": "1942-11-27"}""");
        claim.Value.Should().Be(new Model("Jimi", new(1942, 11, 27)));
        claim.HasValue.Should().BeTrue();
    }

    [Test]
    public void CanConvert_array()
    {
        var claim = new JsonArrayClaim("[1, 2, 3]");
        claim.Value.Should().Equal(1, 2, 3);
        claim.HasValue.Should().BeTrue();
    }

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

public class Custom
{
    [Test]
    public void Not_automatically_selected_for_non_global()
    {
        var converter = new ClaimConverter();
        var claim = converter.Convert(new Claim("resource_access", """{"app":{"roles":["admin","poweruser"]}}"""));
        claim.Should().NotBeOfType<ResourceAccessClaim>();
    }

    [Test]
    public void Automatically_selected_forglobal()
    {
        var converter = ClaimConverter.Global;
        var claim = converter.Convert(new Claim("resource_access", """{"app":{"roles":["admin","poweruser"]}}"""));
        claim.Should().BeOfType<ResourceAccessClaim>();
    }

    [Test]
    public void Can_convert()
    {
        var claim = new ResourceAccessClaim("""{"app":{"roles":["admin","poweruser"]}}""");
        claim.Should().BeEquivalentTo(new ResourceAccessClaim(["admin", "poweruser"]));
    }

    [Test]
    public void Selects()
    {
        ClaimCollection claims = [new Claim("resource_access", """{"app":{"roles":["admin","poweruser"]}}""")];

        claims.FindFirst<ResourceAccessClaim>()!.Value
            .Should().Equal("admin", "poweruser");
    }

    [ClaimType("resource_access")]
    private sealed class ResourceAccessClaim : Claim<ImmutableArray<string>>
    {
        public ResourceAccessClaim(string json) : base("resource_access", json, JsonClaimValueTypes.Json) { }

        public ResourceAccessClaim(ImmutableArray<string> roles)
            : this(JsonSerializer.Serialize(new Data { App = new() { Roles = roles } }))

            => Value = roles;

        public ResourceAccessClaim(Claim claim) : base(claim) { }

        protected override bool TryConvert(out ImmutableArray<string> value)
        {
            value = [.. JsonSerializer.Deserialize<Data>(Raw)?.App?.Roles.Where(r => r is { Length: > 0 }) ?? []];
            return true;
        }

        private sealed class Data()
        {
            [JsonPropertyName("app")]
            public App? App { get; init; }
        }

        private sealed class App()
        {
            [JsonPropertyName("roles")]
            public ImmutableArray<string> Roles { get; init; } = [];
        }
    }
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
