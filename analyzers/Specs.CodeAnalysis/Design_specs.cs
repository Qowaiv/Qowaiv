using System.Reflection;

namespace Design_specs;

public class Rules
{
    [Test]
    [MethodDataSource(nameof(Types))]
    public void in_Qowaiv_CodeAnalysis_Rules_namespace(Type type)
        => type.Namespace.Should().Be("Qowaiv.CodeAnalysis.Rules");

    [Test]
    [MethodDataSource(nameof(Types))]
    public void inherits_from_CodeFix(Type type)
       => type.Should().BeAssignableTo<Qowaiv.CodeAnalysis.Diagnostics.CodingRule>();

    [Test]
    [MethodDataSource(nameof(Types))]
    public void for_CSharp(Type type)
        => type.GetCustomAttribute<DiagnosticAnalyzerAttribute>()!
        .Languages.Should().BeEquivalentTo("C#");

    private static IEnumerable<Type> Types => typeof(Rule).Assembly
            .GetTypes()
            .Where(t => !t.IsAbstract && t.IsAssignableTo(typeof(DiagnosticAnalyzer)));
}

public class CodeFixes
{
    [Test]
    [MethodDataSource(nameof(Types))]
    public void in_Qowaiv_CodeAnalysis_Rules_namespace(Type type)
        => type.Namespace.Should().Be("Qowaiv.CodeAnalysis.CodeFixes");

    [Test]
    [MethodDataSource(nameof(Types))]
    public void inherits_from_CodeFix(Type type)
        => type.Should().BeAssignableTo<Qowaiv.CodeAnalysis.CodeFixes.Diagnostics.CodeFix>();

    [Test]
    [MethodDataSource(nameof(Types))]
    public void for_CSharp(Type type)
        => type.GetCustomAttribute<ExportCodeFixProviderAttribute>()!
        .Languages.Should().BeEquivalentTo("C#");

    private static IEnumerable<Type> Types => typeof(Qowaiv.CodeAnalysis.CodeFixes.Diagnostics.CodeFix).Assembly
            .GetTypes()
            .Where(t => !t.IsAbstract && t.IsAssignableTo(typeof(CodeFixProvider)));
}
