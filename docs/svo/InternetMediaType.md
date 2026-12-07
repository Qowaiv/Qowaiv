# Internet media type
Represents an Internet media type (also known as MIME-type and content type), such as `text/html`.

```csharp
var type = InternetMediaType.Parse("application/vnd.openxmlformats-officedocument.wordprocessingml.document");

type.TopLevel;     // "application"
type.TopLevelType; // InternetMediaTopLevelType.Application
type.Subtype;      // "vnd.openxmlformats-officedocument.wordprocessingml.document"
type.Suffix;       // InternetMediaSuffixType.None
type.IsRegistered; // true
```

## Parsing
`Parse` and `TryParse` accept a top-level type, a slash and a subtype, with an optional suffix such
as `+json` or `+xml`. The result is in lower case. The top-level type is one of `application`,
`audio`, `example`, `image`, `message`, `model`, `multipart`, `text` and `video`, or an unregistered
one that starts with `x-`. Parameters, such as `; charset=UTF-8`, are not accepted.

```csharp
InternetMediaType.Parse("Text/HTML");                          // text/html
InternetMediaType.Parse("application/ld+json").Suffix;         // InternetMediaSuffixType.json
InternetMediaType.TryParse("text/html; charset=UTF-8", out _); // false
InternetMediaType.Parse("?");                                  // InternetMediaType.Unknown
```

`InternetMediaType.Unknown` is `application/octet-stream`, the type for data of an unknown kind.

`IsRegistered` goes by the name only, not by IANA's registry: a type is unregistered when its
top-level type or its subtype starts with `x-` (or its subtype with `x.`), such as
`application/x-www-form-urlencoded`.

In JSON, a media type is a string (`"text/html"`).

## From a file name
`FromFile` gives the media type for the extension of a file name, in any casing. An extension that is
not in Qowaiv's list gives `InternetMediaType.Unknown`.

```csharp
InternetMediaType.FromFile("report.pdf");              // application/pdf
InternetMediaType.FromFile(new FileInfo("photo.jpg")); // image/jpeg
InternetMediaType.FromFile("data.xyz");                // application/octet-stream
```
