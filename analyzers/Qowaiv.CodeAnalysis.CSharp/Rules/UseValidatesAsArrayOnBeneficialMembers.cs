namespace Qowaiv.CodeAnalysis.Rules;

/// <summary>Implements <see cref="Rule.UseValidatesAsArrayOnBeneficialMembers"/>.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UseValidatesAsArrayOnBeneficialMembers()
    : CodingRule(Rule.UseValidatesAsArrayOnBeneficialMembers)
{
    /// <inheritdoc />
    protected override void Register(AnalysisContext context)
        => RegisterSyntaxNodeAction(
            context,
            Report,
            SyntaxKind.PropertyDeclaration,
            SyntaxKind.FieldDeclaration,
            SyntaxKind.Parameter);

    private void Report(SyntaxNodeAnalysisContext context)
    {
        if (context.Node.MemberDeclaration(context.SemanticModel) is { } member
            && member.Attributes.FirstOrDefault(ValidatesAsArray) is { } attr
            && !IsBenefitial(member.Symbol))
        {
            context.ReportDiagnostic(Diagnostic, attr);
        }
    }

    [Pure]
    private static bool IsBenefitial(INamedTypeSymbol? type)
        => type is { TypeKind: TypeKind.Class, IsSealed: false }
        && IsEnumerable(type);

    [Pure]
    private static bool IsEnumerable(ITypeSymbol type)
        => type is { OriginalDefinition.SpecialType: SpecialType.System_Collections_Generic_IEnumerable_T }
        || type.AllInterfaces.Any(i => i is { OriginalDefinition.SpecialType: SpecialType.System_Collections_Generic_IEnumerable_T });

    [Pure]
    private static bool ValidatesAsArray(AttributeDecoration attr)
        => attr.Symbol.Is(SystemType.Qowaiv.Validation.DataAnnotations.ValidatesAsArrayAttribute);
}
