using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;
using Qowaiv.TestTools;
using System.Text.Json.Serialization;

namespace Qowaiv.Json.UnitTests.Models;

[BsonSerializer(typeof(Serializer))]
[JsonConverter(typeof(Converter))]
[global::Newtonsoft.Json.JsonConverter(typeof(NewtonsoftConverter))]
internal readonly struct SvoWithCustomConverter
{
    public static SvoWithCustomConverter FromJson(string json) => default;

    private sealed class Converter : JsonConverter<SvoWithCustomConverter>
    {
        public override SvoWithCustomConverter Read(ref System.Text.Json.Utf8JsonReader reader, Type typeToConvert, System.Text.Json.JsonSerializerOptions options) => default;

        public override void Write(System.Text.Json.Utf8JsonWriter writer, SvoWithCustomConverter value, System.Text.Json.JsonSerializerOptions options) => writer.WriteNullValue();
    }

    private sealed class NewtonsoftConverter : global::Newtonsoft.Json.JsonConverter<SvoWithCustomConverter>
    {
        public override SvoWithCustomConverter ReadJson(global::Newtonsoft.Json.JsonReader reader, Type objectType, SvoWithCustomConverter existingValue, bool hasExistingValue, global::Newtonsoft.Json.JsonSerializer serializer) => default;

        public override void WriteJson(global::Newtonsoft.Json.JsonWriter writer, SvoWithCustomConverter value, global::Newtonsoft.Json.JsonSerializer serializer) => writer.WriteNull();
    }

    private sealed class Serializer : SerializerBase<SvoWithCustomConverter>
    {
        public override SvoWithCustomConverter Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args) => default;
    }
}
