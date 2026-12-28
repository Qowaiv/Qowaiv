namespace Qowaiv.Internals;

internal partial class ConventionBasedSerializer<TSvo> : JsonConverter
{
    /// <inheritdoc />
    [Pure]
    public override bool CanConvert(Type objectType)
        => objectType == typeof(TSvo) && TypeIsSupported;

    /// <inheritdoc />
    [Impure]
    public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        Guard.NotNull(reader);
        Guard.NotNull(objectType);

        var type = objectType;
        var isNullable = type != objectType || objectType.IsClass;

        try
        {
            return (reader.TokenType, reader.Value) switch
            {
                // Empty value for null-ables.
                (JsonToken.Null, _) /*...........*/ => isNullable ? null : Activator.CreateInstance(objectType),
                (JsonToken.String, string s) /*..*/ => fromJsonString(s),
                (JsonToken.Float, decimal d) /*..*/ => fromJsonDecimal is { } fromjson ? fromjson(d) : fromJsonDouble(Convert.ToDouble(d)),
                (JsonToken.Float, double d) /*...*/ => fromJsonDouble(d),
                (JsonToken.Integer, long l) /*...*/ => fromJsonLong(l),
                (JsonToken.Boolean, bool b) /*...*/ => fromJsonBool(b),
                (JsonToken.Date, DateTime dt) /*.*/ => fromJsonString(dt.ToString(CultureInfo.InvariantCulture)),

                // Other scenario's are not supported.
                _ => throw new JsonSerializationException($"Unexpected token parsing {objectType.FullName}. {reader.TokenType} is not supported."),
            };
        }

        // We want to communicate exceptions as JSON serialization exceptions.
        catch (Exception x)
        {
            if (x is JsonSerializationException or JsonReaderException)
            {
                throw;
            }

            throw new JsonSerializationException(x.Message, x);
        }
    }

    /// <inheritdoc />
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        Guard.NotNull(writer);

        if (value is TSvo json && ToJson(json) is { } node)
        {
            writer.WriteValue(node);
        }
        else
        {
            writer.WriteNull();
        }
    }
}
