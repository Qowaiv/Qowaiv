# Wildcard pattern
Represents a pattern to match strings, using wildcard characters ? and *. It
also supports the use of SQL wildcard characters _ and %.

`?` matches one character, and `*` any number of characters, none included. A `WildcardPattern` is
not a Single Value Object: it is a class with an `IsMatch` method.

```csharp
WildcardPattern.IsMatch("t?st*", "testing"); // true
WildcardPattern.IsMatch("t?st*", "toast");   // false

var markdown = new WildcardPattern("*.md");
markdown.IsMatch("README.md");    // true
markdown.IsMatch("notes.md.bak"); // false
```

## Case
Matching is case-sensitive, unless the comparison type ignores case (`CurrentCultureIgnoreCase`,
`InvariantCultureIgnoreCase` or `OrdinalIgnoreCase`):

```csharp
markdown.IsMatch("README.MD"); // false

var anyCase = new WildcardPattern("*.md", WildcardPatternOptions.None, StringComparison.OrdinalIgnoreCase);
anyCase.IsMatch("README.MD");  // true
```

## Options
- `WildcardPatternOptions.SqlWildcards`: `_` and `%` instead of `?` and `*`, which then match only
  themselves.
- `WildcardPatternOptions.SingleOrTrailing`: a `?` matches one character or none, so `1???` matches
  1, 12, 123 and 1234.

```csharp
var sql = new WildcardPattern("Qow_iv%", WildcardPatternOptions.SqlWildcards, StringComparison.Ordinal);
sql.IsMatch("Qowaiv.Validation"); // true

WildcardPattern.IsMatch("1???", "12", WildcardPatternOptions.SingleOrTrailing, StringComparison.Ordinal); // true
```

The options can be combined. A pattern can't be empty, nor have two multiple-character wildcards in a
row (`**`, or `%%` with SQL wildcards): the constructor then throws an `ArgumentException`. There is no
escape character.
