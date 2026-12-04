# Custom Single Value Object
Creating SVOs for the scope of (just) a project, might feel like a burden that
is not worth the effort. To reduce the burden, the
[Qowaiv.CodeGeneration.SingleValueObjects](https://www.nuget.org/packages/Qowaiv.CodeGeneration.SingleValueObjects/)
package generates the code: decorate a `partial struct` with `[Svo<TBehavior>]`,
where the behavior defines the rules of the SVO.

``` C#
[Svo<ForMySvo>]
public readonly partial struct MySvo { }

public sealed class ForMySvo : SvoBehavior { /* .. */ }
```

For identifiers, the package has `[Id<TBehavior, TValue>]`, with behaviors for
`Guid`, `Uuid`, `int`, `long`, and `string` based identifiers; see the
[package's README](https://github.com/Qowaiv/Qowaiv/blob/main/src/Qowaiv.CodeGeneration.SingleValueObjects/README.md).

Just having this definition might prevent some primitive obsession, but
by implementing some custom behavior, we can achieve some nice results.


## Validation
Ensuring the validity of an SVO is key. The following mechanisms are provided:

### Setting the minimum and/or maximum length
By simply setting the `MinLength` and/or the `MaxLength` strings exceeding
these constraints are rejected:

``` C#
public sealed class ForMySvo : SvoBehavior
{
    public override int MinLength => 3;
    public override int MaxLength => 9;
}
```

### A regular expression pattern
If defined, the `Regex` pattern can act as a second line of defense. As in the
following example, where we ensure that all characters that make up the SVO are
alphanumeric:

``` C#
public sealed class ForMySvo : SvoBehavior
{
    public override Regex Pattern => new("^([A-Z][0-9])+$");
}
```

### Overriding the validation method
For more complex scenarios, the first options provided might not be sufficient.
Therefore, it is also possible to override `IsValid()`:

``` C#
public sealed class ForMySvo : SvoBehavior
{
    public override bool IsValid(string str, IFormatProvider? formatProvider, out string validated)
    {
        if (long.TryParse(str, out var number))
        {
            validated = number.ToString("000");
            return true;
        }
        else
        {
            validated = default;
            return false;
        }
    }
}
```

### Normalizing input
Before the input string is validated, the `NormalizeInput()` method is called.
By default the input is trimmed, but if preferred, extra measures can be taken:

```  C#
public sealed class ForMySvo : SvoBehavior
{
    public override string NormalizeInput(string str, IFormatProvider formatProvider) 
        => str?.Replace("-", "").ToUpperInvariant()
        ?? string.Empty;
}
```

## Formatting
By default the formatting is simple: `string.Empty` for the empty state, `"?"`
for the unknown state, and the internally stored string for the rest. The empty
state behavior is not overridable, the other two are:

```  C#
public sealed class ForMySvo : SvoBehavior
{
    public override string FormatUnknown(string? format, IFormatProvider? formatProvider) 
        => "Unknown";

    public override string Format(string str, string? format, IFormatProvider? formatProvider)
        => format == "l"
        ? str.ToLower()
        : str;
}
```

## Members of your own
The generated struct is `partial`, so members of your own can be added to it.
