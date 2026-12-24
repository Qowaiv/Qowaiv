#pragma warning disable S3903 // Types should be defined in named namespaces
// This type checks if the build of a custom SVO without a namespace present works

[Svo<Behavior>]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S1210:\"Equals\" and the comparison operators should be overridden when implementing \"IComparable\"", Justification = "Sorting is sufficient")]
public readonly partial struct GlobalSvo
{
    private sealed class Behavior : SvoBehavior
    {
        public override string NormalizeInput(string? str, IFormatProvider? formatProvider)
            => str?.ToUpperInvariant() ?? string.Empty;
    }
}
