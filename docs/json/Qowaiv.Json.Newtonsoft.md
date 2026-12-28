# Qowaiv.Json.Newtonsoft
[Newtonsoft.Json](https://www.newtonsoft.com/json)'s converter was the .NET
de facto default, until .NET Core 3.0. Qowaiv does not have _out-of-the-box_
support for Newtonsoft, but with the `Qowaiv.Json.Newtonsoft` package, seamless
integration can be added.

Types decorated with `[JsonConverter]` are skipped; their own converter is used.

## Installation
``` bash
dotnet add package Qowaiv.Json.Newtonsoft
```

## Register the converter
To globally register the converter:
```csharp
QowaivJsonConverter.Register();
```

Or, if you work with .NET core Web API:

``` bash
dotnet add package Microsoft.AspNetCore.Mvc.NewtonsoftJson
```

```csharp
using Qowaiv.Json.Newtonsoft;

public class Startup
{
    public void ConfigureServices(IServiceCollection services) => services
        .AddMvc()
        .AddNewtonsoftJson(options =>
        {
            options.FloatParseHandling = FloatParseHandling.Decimal,
            options.SerializerSettings.Converters.Add(new QowaivJsonConverter());
        });
}
```

## Amount and Percentage Deserialization with Newtonsoft.Json and .NET 11.0
When deserializing decimal-based SVOs using Newtonsoft.Json, the new double-to-decimal
conversion behavior introduced in .NET 11.0 can lead to unexpected results.

For example, parsing "1.04" may result in an Amount value of 1.0400000000000000355271367880.

By default, Newtonsoft.Json uses FloatParseHandling.Double. Changing this to FloatParseHandling.Decimal
avoids the precision loss, ensuring that parsing "1.04" results in an Amount value of 1.04.
