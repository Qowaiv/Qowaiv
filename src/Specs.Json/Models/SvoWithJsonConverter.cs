using System.Text.Json.Serialization;

namespace Qowaiv.Json.UnitTests.Models;

[JsonConverter(typeof(Converter))]
[global::Newtonsoft.Json.JsonConverter(typeof(NewtonsoftConverter))]
internal readonly struct SvoWithJsonConverter
{
    public static SvoWithJsonConverter FromJson(string json) => default;

    private sealed class Converter : JsonConverter<SvoWithJsonConverter>
    {
        public override SvoWithJsonConverter Read(ref System.Text.Json.Utf8JsonReader reader, Type typeToConvert, System.Text.Json.JsonSerializerOptions options) => default;

        public override void Write(System.Text.Json.Utf8JsonWriter writer, SvoWithJsonConverter value, System.Text.Json.JsonSerializerOptions options) => writer.WriteNullValue();
    }

    private sealed class NewtonsoftConverter : global::Newtonsoft.Json.JsonConverter<SvoWithJsonConverter>
    {
        public override SvoWithJsonConverter ReadJson(global::Newtonsoft.Json.JsonReader reader, Type objectType, SvoWithJsonConverter existingValue, bool hasExistingValue, global::Newtonsoft.Json.JsonSerializer serializer) => default;

        public override void WriteJson(global::Newtonsoft.Json.JsonWriter writer, SvoWithJsonConverter value, global::Newtonsoft.Json.JsonSerializer serializer) => writer.WriteNull();
    }
}
