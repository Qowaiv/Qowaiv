#pragma warning disable S3903 // Types should be defined in named namespaces
// This type checks if the build of a custom SVO without a namespace present works

[Svo<Behavior>]
public readonly partial struct GlobalSvo
{
    private sealed class Behavior : SvoBehavior
    {
        public override string NormalizeInput(string? str, IFormatProvider? formatProvider)
            => str?.ToUpperInvariant() ?? string.Empty;
    }
}
