# Qowaiv Validation Xml/Xsd

XML/XSD schema validation integrated with the `Result<T>` abstraction.
Supports validating `XDocument` instances directly and round-trip validation
of models via `SchemaValidator<TModel>`.

## Validating an XDocument

Validate an XML document against one or more XSD schemas:

```csharp
var document = XDocument.Parse("<some xml />");
Result<XDocument> result = document.Validate(schema);
```

The schema can be a `System.IO.Stream`, `System.Xml.Schema.XmlSchema`, or
`System.Xml.Schema.XmlSchemaSet`.

```csharp
// From a stream (e.g. embedded resource)
Result<XDocument> fromStream = document.Validate(schemaStream);

// From a single schema
Result<XDocument> fromSchema = document.Validate(xmlSchema);

// From a schema set
Result<XDocument> fromSchemaSet = document.Validate(schemaSet);
```

## SchemaValidator&lt;TModel&gt;

A validator that round-trips a model through XML serialization and validates
against XSD schemas. The model type must be XML-serializable.

```csharp
var validator = new SchemaValidator<MyModel>(schemaStream);

// Validate an existing model (serializes to XML, validates, returns result)
Result<MyModel> validated = validator.Validate(model);

// Validate and deserialize from an XML stream
Result<MyModel> fromXmlStream = validator.Deserialize(xmlStream);

// Validate and deserialize from an XML string
Result<MyModel> fromXmlString = validator.Deserialize(xmlString);
```

### Schema source overloads

```csharp
// From a stream
var fromStream = new SchemaValidator<TModel>(schemaStream);

// From a single schema
var fromSchema = new SchemaValidator<TModel>(xmlSchema);

// From a schema set
var fromSchemaSet = new SchemaValidator<TModel>(schemaSet);
```

## Building schema sets

Use the fluent `Append` method to build a schema set:

```csharp
var schemas = new XmlSchemaSet()
    .Append(schema1)
    .Append(schema2);
```

## Error messages

XML validation errors are collected as `IValidationMessage` instances with
XPath-based property names for precise error location (e.g.
`/root/element[0]/child[3]`).
