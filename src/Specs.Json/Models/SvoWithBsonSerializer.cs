using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;

namespace Qowaiv.Json.UnitTests.Models;

[BsonSerializer(typeof(Serializer))]
internal readonly struct SvoWithBsonSerializer
{
    public static SvoWithBsonSerializer FromJson(string json) => default;

    private sealed class Serializer : SerializerBase<SvoWithBsonSerializer>
    {
        public override SvoWithBsonSerializer Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args) => default;
    }
}

