namespace Specs.TestTools;

/// <summary>Answers questions about the public API of the Qowaiv packages.</summary>
public static partial class QowaivApi
{
    /// <summary>True if the symbol (or one of its type arguments) is defined by a Qowaiv assembly.</summary>
    public static bool Defines(ISymbol? symbol) => symbol switch
    {
        null => false,
        INamespaceSymbol ns => ns.ConstituentNamespaces.Any(n => IsQowaiv(n.ContainingAssembly)),
        INamedTypeSymbol type => IsQowaiv(type.ContainingAssembly) || type.TypeArguments.Any(Defines),
        IArrayTypeSymbol array => Defines(array.ElementType),
        _ => IsQowaiv(symbol.ContainingAssembly),
    };

    /// <summary>The receiver types of the Qowaiv extension methods with the name.</summary>
    /// <remarks>Obsolete extension methods are left out.</remarks>
    public static IReadOnlyCollection<string> ExtensionReceivers(Compilation compilation, string name)
    {
        var statics = PublicTypes(compilation).Where(t => t.IsStatic).ToArray();

        var classic = statics
            .SelectMany(t => t.GetMembers(name))
            .OfType<IMethodSymbol>()
            .Where(m => m.IsExtensionMethod && m.DeclaredAccessibility == Accessibility.Public && !IsObsolete(m))
            .Select(m => m.Parameters[0].Type);

        var blocks = statics
            .SelectMany(t => t.GetTypeMembers())
            .Where(t => t.IsExtension && t.ExtensionParameter is { })
            .SelectMany(t => t.GetMembers(name).Where(m => m.DeclaredAccessibility == Accessibility.Public && !IsObsolete(m)).Select(_ => t.ExtensionParameter!.Type));

        var obsolete = statics
            .SelectMany(t => t.GetTypeMembers())
            .Where(t => t.IsExtension && t.ExtensionParameter is { } && t.GetMembers(name).Any(IsObsolete))
            .Select(t => t.ExtensionParameter!.Type)
            .ToHashSet<ITypeSymbol>(SymbolEqualityComparer.Default);

        return [.. classic.Concat(blocks)
            .Where(t => !obsolete.Contains(t) || blocks.Contains(t, SymbolEqualityComparer.Default))
            .Select(t => t.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)];
    }

    private static bool IsObsolete(ISymbol symbol)
        => symbol.GetAttributes().Any(a => a.AttributeClass?.ToDisplayString() == "System.ObsoleteAttribute");

    /// <summary>The public Qowaiv type with the name, if there is exactly one.</summary>
    public static INamedTypeSymbol? Type(Compilation compilation, string name)
        => PublicTypes(compilation).Where(t => t.Name == name).ToArray() is [var single] ? single : null;

    /// <summary>The (at most three) public, not obsolete members of the type with a name most like <paramref name="name"/>.</summary>
    public static IReadOnlyCollection<string> SimilarMembers(ITypeSymbol type, string name)
        => [.. type.GetMembers()
            .Where(m => m.DeclaredAccessibility == Accessibility.Public && m.CanBeReferencedByName && !IsObsolete(m))
            .Select(m => m.Name)
            .Distinct(StringComparer.Ordinal)
            .Where(m => m != name)
            .Select(m => (Name: m, Score: Similarity(m, name)))
            .Where(m => m.Score >= 0.5)
            .OrderByDescending(m => m.Score)
            .ThenBy(m => m.Name, StringComparer.Ordinal)
            .Select(m => m.Name)
            .Take(3)];

    /// <summary>
    /// The share of the words (split on casing) the names have in common;
    /// at least 0.5 if one name contains the other, and 0.8 if they differ by a typo.
    /// </summary>
    private static double Similarity(string a, string b)
    {
        var x = Words(a);
        var y = Words(b);
        var shared = (double)x.Intersect(y, StringComparer.OrdinalIgnoreCase).Count() / x.Union(y, StringComparer.OrdinalIgnoreCase).Count();
        var contains = a.Contains(b, StringComparison.OrdinalIgnoreCase) || b.Contains(a, StringComparison.OrdinalIgnoreCase) ? 0.5 : 0;
        var typo = Distance(a, b) <= 2 ? 0.8 : 0;
        return Math.Max(shared, Math.Max(contains, typo));
    }

    private static string[] Words(string name) => [.. Word().Matches(name).Select(m => m.Value)];

    private static int Distance(string a, string b)
    {
        var previous = Enumerable.Range(0, b.Length + 1).ToArray();
        for (var i = 1; i <= a.Length; i++)
        {
            var current = new int[b.Length + 1];
            current[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var substitution = previous[j - 1] + (char.ToUpperInvariant(a[i - 1]) == char.ToUpperInvariant(b[j - 1]) ? 0 : 1);
                current[j] = Math.Min(Math.Min(previous[j] + 1, current[j - 1] + 1), substitution);
            }
            previous = current;
        }
        return previous[b.Length];
    }

    private static IEnumerable<INamedTypeSymbol> PublicTypes(Compilation compilation)
        => compilation.SourceModule.ReferencedAssemblySymbols
            .Where(IsQowaiv)
            .SelectMany(a => Types(a.GlobalNamespace))
            .Where(t => t.DeclaredAccessibility == Accessibility.Public);

    private static IEnumerable<INamedTypeSymbol> Types(INamespaceSymbol ns)
        => ns.GetTypeMembers().Concat(ns.GetNamespaceMembers().SelectMany(Types));

    private static bool IsQowaiv(IAssemblySymbol? assembly)
        => assembly?.Name.StartsWith("Qowaiv", StringComparison.Ordinal) is true;

    [GeneratedRegex("[A-Z]?[a-z0-9]+|[A-Z]+(?![a-z])")]
    private static partial Regex Word();
}
