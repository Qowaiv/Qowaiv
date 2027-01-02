using Microsoft.CodeAnalysis;
using System.Threading;

namespace Qowaiv.CodeGeneration.SingleValueObjects;

/// <summary>A generator for creating ID-based single value objects.</summary>
[Generator]
[ExcludeFromCodeCoverage/* Tested by the code it generates */]
public sealed class IdGenerator : BaseGenerator<IdParameters>
{
    /// <inheritdoc />
    protected override string MetadataName => "Qowaiv.Customization.IdAttribute`2";

    /// <inheritdoc />
    [Pure]
    protected override IdParameters Collect(GeneratorAttributeSyntaxContext context, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        var symbol = (INamedTypeSymbol)context.TargetSymbol;
        var attr = context.Attributes.First(m => $"{m.AttributeClass?.ContainingNamespace}.{m.AttributeClass?.MetadataName}" == MetadataName).AttributeClass!;

        return new()
        {
            Svo = symbol.Name,
            Behavior = FullName(attr.TypeArguments[0]),
            Raw = FullName(attr.TypeArguments[1]),
            Namespace = symbol.ContainingNamespace.IsGlobalNamespace
                ? Namespace.Empty
                : symbol.ContainingNamespace.ToString(),
        };
    }

    /// <inheritdoc />
    [Pure]
    protected override Code Generate(SourceProductionContext context, IdParameters parameters)
        => new IdTemplate(parameters);
}
