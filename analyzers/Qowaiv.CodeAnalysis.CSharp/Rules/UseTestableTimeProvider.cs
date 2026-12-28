namespace Qowaiv.CodeAnalysis.Rules;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UseTestableTimeProvider() : CodingRule(Rule.UseTestableTimeProvider)
{
    protected override void Register(AnalysisContext context)
        => RegisterSyntaxNodeAction(context, Report, SyntaxKind.IdentifierName);

    private void Report(SyntaxNodeAnalysisContext context)
    {
        if (IsDateTimeProvider(context.Node.Name())
            && context.SemanticModel.GetSymbolInfo(context.Node, context.CancellationToken).Symbol is IPropertySymbol property
            && (property.MemberOf(SystemType.System.DateTime) || property.MemberOf(SystemType.System.DateTimeOffset)))
        {
            context.ReportDiagnostic(Diagnostic, context.Node.Parent!);
        }
    }

    private static bool IsDateTimeProvider(string? name)
        => nameof(DateTime.Now).Equals(name)
        || nameof(DateTime.UtcNow).Equals(name)
        || nameof(DateTime.Today).Equals(name);
}
