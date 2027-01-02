# Specs.Documentation
These specs compile the C# examples of the documentation against the current
code, so an example that uses an API that was changed, removed, or made
obsolete fails the build.

## What is checked
Every fenced C# code block (```` ``` C# ````, ```` ```csharp ````, or ```` ```cs ````) in:
* `README.md`;
* `docs/**/*.md`, the pages of qowaiv.org;
* the `README.md` files below `analyzers/`, `example/`, `src/`, and `tools/`,
  which include the READMEs of the NuGet packages.

Each block is one test, named after the file and the line of its opening fence,
for example `compile_against_the_current_code(docs/svo/YesNo.md:7)`.

## How an example is compiled
Examples are compiled with [Roslyn](https://github.com/dotnet/roslyn) against
the Qowaiv projects this project references, with every Qowaiv namespace (and
the common `System` ones) imported, as examples leave out their usings. The
source generators of `Qowaiv.CodeGeneration.SingleValueObjects` and
`Qowaiv.Diagnostics.Contracts` run on the examples, as they would in a project
that uses those packages.

An example is compiled as a regular C# file (top-level statements, types,
namespaces) and, if that gives errors, as a script (members and statements in
any order); the outcome with the fewest errors is kept.

## What fails a test
Examples are fragments: they use names they never declare (`model`,
`GetModel()`, `MyModel`) and placeholders like `/* ... */`. So not every
compiler error fails the test:
* the use of an obsolete member of a Qowaiv package (or of another referenced
  assembly) always fails;
* an error fails if it involves a Qowaiv type or member, and no type the
  example made up: a member that does not exist, arguments that do not fit, an
  operator or conversion that is not defined, a constraint that is not met;
* syntax errors, and errors on a bare name (a name not preceded by `X.`), are
  ignored: that name is most likely one the example made up;
* a call with only a comment between its parentheses, like
  `Scan(/* assembly to scan */)`, leaves its arguments to the reader: missing
  arguments are ignored there.

A renamed or removed Qowaiv type that an example refers to by its bare name is
therefore not found. In general, an API is made obsolete before it is removed,
and the obsolete warning is found.

## When a test fails
The message names the file and line of the example, shows each line that does
not compile with what the compiler says about it, and, where it can, gives a
hint: members with a similar name, the overloads that exist, or the types an
extension method is defined for. For example:

```
The C# example in docs/svo/YesNo.md at line 7 no longer compiles against the current code.

  line 12: if (!answer.Known)
                       ^^^^^
  CS1061: 'YesNo' does not contain a definition for 'Known' and no accessible extension method 'Known' accepting a first argument of type 'YesNo' could be found (are you missing a using directive or an assembly reference?)
  Members of YesNo with a similar name: IsKnown, Unknown, IsEmptyOrUnknown.

Update the example to the current API: https://github.com/Qowaiv/Qowaiv/blob/main/docs/svo/YesNo.md?plain=1#L7
If it is not meant to compile, put <!-- snippet: skip --> on the line above its opening fence.
```

## Examples that do not compile on purpose
Put `<!-- snippet: skip -->` on the line above the opening fence; a reason may
follow `skip`. The test of that block is then reported as skipped:

````
<!-- snippet: skip, the missing argument is what the rule reports -->
``` C#
var id = Uuid.Parse();
```
````

## Adding a package
When a new package gets documentation, add its project to the
`Documented packages` of `Specs.Documentation.csproj`, so its examples compile
against it.
