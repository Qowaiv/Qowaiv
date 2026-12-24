using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>JSON-related <see cref="ClaimValueTypes"/>.</summary>
public static class JsonClaimValueTypes
{
    /// <summary>Indicates the Value is a JSON object.</summary>
    public const string Json = "JSON";

    /// <summary>Indicates the Value is a JSON array.</summary>
    public const string JsonArray = "JSON_ARRAY";

    /// <summary>Indicates the Value is JSON null.</summary>
    public const string JsonNull = "JSON_NULL";
}
