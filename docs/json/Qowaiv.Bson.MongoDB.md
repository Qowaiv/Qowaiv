# Qowaiv.Bson.MongoDB
[MongoDB](https://www.mongodb.com/docs/drivers/csharp/) is a cross-platform
document-oriented database program. Classified as a NoSQL database program,
MongoDB uses BSON documents with a schema. The .NET library provides a
mechanism to convert objects from and to BSON.

Types decorated with `[BsonSerializer]` are skipped; their own serializer is used.

## Installation
``` bash
dotnet add package Qowaiv.Bson.MongoDB
```

## Register the converter
To globally register the converter:

```csharp
BsonSerializer.RegisterSerializationProvider(new QowaivBsonSerializationProvider());
```

## Amount and Percentage Deserialization with Newtonsoft.Json and .NET 11.0
When deserializing decimal-based SVOs, the new double-to-decimal
conversion behavior introduced in .NET 11.0 can lead to unexpected results.

For example, parsing "1.04" may result in an Amount value of 1.0400000000000000355271367880.
By rounding to 15 decimal places, the old behavior is preserved at the expense of precision.
This ought to be precise enought 
