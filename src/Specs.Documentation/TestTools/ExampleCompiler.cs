using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace Specs.TestTools;

/// <summary>Compiles code examples against the assemblies this project references.</summary>
/// <remarks>
/// Examples do not show their usings, so every namespace of the Qowaiv packages is
/// imported. An example is compiled as a regular file (top-level statements, types,
/// namespaces) and, if that gives errors, as a script (members and statements in any
/// order); the outcome with the fewest errors is kept.
/// </remarks>
public static class ExampleCompiler
{
    /// <summary>The name of the assembly an example is compiled to.</summary>
    public const string AssemblyName = "CodeExample";

    private static readonly CSharpParseOptions RegularFile = new(LanguageVersion.Preview);
    private static readonly CSharpParseOptions ScriptFile = new(LanguageVersion.Preview, kind: SourceCodeKind.Script);
    private static readonly Lazy<Setup> Shared = new(Setup.Create);

    /// <summary>Compiles the code.</summary>
    public static CompiledExample Compile(string code)
    {
        var setup = Shared.Value;
        var regular = setup.AsRegularFile(code);
        if (regular.Errors == 0) return regular;

        var script = setup.AsScript(code);
        return script.Errors <= regular.Errors ? script : regular;
    }

    /// <summary>The namespaces an example is compiled with.</summary>
    public static IReadOnlyCollection<string> Usings => Shared.Value.Imports;

    private sealed class Setup
    {
        private static readonly string[] BaseUsings =
        [
            "System", "System.Collections.Generic", "System.ComponentModel", "System.ComponentModel.DataAnnotations",
            "System.Diagnostics", "System.Diagnostics.CodeAnalysis", "System.Globalization", "System.IO", "System.Linq",
            "System.Text", "System.Text.Json", "System.Text.Json.Serialization", "System.Text.RegularExpressions",
            "System.Threading", "System.Threading.Tasks", "System.Xml", "System.Xml.Linq", "System.Xml.Serialization",
            "AwesomeAssertions", "FluentValidation", "MongoDB.Bson", "Newtonsoft.Json", "TUnit.Core", "TUnit.Core.Converters",
            "Qowaiv.Diagnostics.Contracts",
        ];

        private readonly CSharpCompilation library;
        private readonly CSharpCompilation console;
        private readonly CSharpCompilation script;
        private readonly ISourceGenerator[] generators;

        private Setup(IReadOnlyList<MetadataReference> references, string[] imports, ISourceGenerator[] generators)
        {
            Imports = imports;
            this.generators = generators;

            var options = new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable,
                allowUnsafe: true);

            var globalUsings = CSharpSyntaxTree.ParseText(string.Concat(imports.Select(u => $"global using {u};\n")), RegularFile);
            library = CSharpCompilation.Create(AssemblyName, [globalUsings], references, options);
            console = library.WithOptions(options.WithOutputKind(OutputKind.ConsoleApplication));
            script = CSharpCompilation.CreateScriptCompilation(AssemblyName, null, references, options.WithUsings(imports));
        }

        public IReadOnlyCollection<string> Imports { get; }

        public CompiledExample AsRegularFile(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code, RegularFile, path: "example.cs");
            var hasStatements = tree.GetCompilationUnitRoot().Members.OfType<GlobalStatementSyntax>().Any();
            var compilation = (hasStatements ? console : library).AddSyntaxTrees(tree);

            CSharpGeneratorDriver
                .Create(generators, parseOptions: RegularFile)
                .RunGeneratorsAndUpdateCompilation(compilation, out var generated, out _);

            return new(generated, tree);
        }

        public CompiledExample AsScript(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code, ScriptFile, path: "example.csx");
            return new(script.AddSyntaxTrees(tree), tree);
        }

        public static Setup Create()
        {
            var references = AssemblyReferences();
            references.Add(ContractAttributes(references));
            return new(references, NamespacesToImport(references), Generators("Qowaiv.CodeGeneration.SingleValueObjects"));
        }

        /// <summary>The assemblies of the test host: .NET, the Qowaiv packages, and their dependencies.</summary>
        private static List<MetadataReference> AssemblyReferences()
        {
            string[] generators = ["Qowaiv.CodeGeneration.SingleValueObjects", "Qowaiv.Diagnostics.Contracts"];
            var own = typeof(ExampleCompiler).Assembly.GetName().Name;

            return [.. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Where(path => Path.GetFileNameWithoutExtension(path) is var name
                    && name != own
                    && !generators.Contains(name)
                    && !name.StartsWith("Microsoft.CodeAnalysis", StringComparison.Ordinal))
                .DistinctBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                .Where(IsManaged)
                .Select(path => MetadataReference.CreateFromFile(path))];
        }

        /// <summary>
        /// Qowaiv.Diagnostics.Contracts generates its (internal) attributes into the
        /// project that uses it. They are generated once, into an assembly that gives
        /// the examples access to its internals.
        /// </summary>
        private static PortableExecutableReference ContractAttributes(IReadOnlyList<MetadataReference> references)
        {
            var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable);
            var visible = CSharpSyntaxTree.ParseText(
                $"[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"{AssemblyName}\")]",
                RegularFile);

            CSharpGeneratorDriver
                .Create(Generators("Qowaiv.Diagnostics.Contracts"), parseOptions: RegularFile)
                .RunGeneratorsAndUpdateCompilation(
                    CSharpCompilation.Create("Qowaiv.Diagnostics.Contracts.Attributes", [visible], references, options),
                    out var attributes,
                    out _);

            using var stream = new MemoryStream();
            var result = attributes.Emit(stream);

            return result.Success
                ? MetadataReference.CreateFromImage(stream.ToArray())
                : throw new InvalidOperationException(
                    "Could not compile the attributes of Qowaiv.Diagnostics.Contracts:\n"
                    + string.Join('\n', result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
        }

        /// <summary><see cref="BaseUsings"/>, and the namespaces of the Qowaiv packages with public types.</summary>
        private static string[] NamespacesToImport(IReadOnlyList<MetadataReference> references)
        {
            var probe = CSharpCompilation.Create("probe", references: references);
            var known = new HashSet<string>(StringComparer.Ordinal);
            var qowaiv = new SortedSet<string>(StringComparer.Ordinal);
            Collect(probe.GlobalNamespace);

            return [.. BaseUsings.Where(known.Contains).Union(qowaiv, StringComparer.Ordinal)];

            void Collect(INamespaceSymbol ns)
            {
                var name = ns.ToDisplayString();
                known.Add(name);
                if (QowaivApi.Defines(ns) && ns.GetTypeMembers().Any(t => t.DeclaredAccessibility == Accessibility.Public))
                {
                    qowaiv.Add(name);
                }
                foreach (var child in ns.GetNamespaceMembers()) Collect(child);
            }
        }

        private static ISourceGenerator[] Generators(string assemblyName) => [.. System.Reflection.Assembly.Load(assemblyName)
            .GetTypes()
            .Where(t => !t.IsAbstract
                && t.IsDefined(typeof(GeneratorAttribute), inherit: false)
                && typeof(IIncrementalGenerator).IsAssignableFrom(t))
            .Select(t => ((IIncrementalGenerator)Activator.CreateInstance(t, nonPublic: true)!).AsSourceGenerator())];

        private static bool IsManaged(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                using var reader = new PEReader(stream);
                return reader.HasMetadata && reader.GetMetadataReader().IsAssembly;
            }
            catch (BadImageFormatException)
            {
                return false;
            }
        }
    }
}

/// <summary>A compiled code example.</summary>
/// <param name="Compilation">The compilation, generated code included.</param>
/// <param name="Tree">The syntax tree of the example.</param>
public sealed record CompiledExample(Compilation Compilation, SyntaxTree Tree)
{
    /// <summary>The diagnostics reported on the example (not on generated code).</summary>
    public IReadOnlyList<Diagnostic> Diagnostics { get; } = [.. Compilation.GetDiagnostics().Where(d => d.Location.SourceTree == Tree)];

    /// <summary>The number of errors reported on the example.</summary>
    public int Errors => Diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error);
}
