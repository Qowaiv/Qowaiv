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
        if (context.Node.MemberDeclaration(context.SemanticModel) is { Symbol: not null } member
            && member.Attributes.FirstOrDefault(ValidatesAsArray) is { } attr
            && !IsBeneficial(member.Symbol))
        {
            context.ReportDiagnostic(Diagnostic, attr);
        }
    }

    [Pure]
    private static bool IsBeneficial(ITypeSymbol type)
        => type is not IArrayTypeSymbol
        && IsEnumerable(type)
        // A non-generic IEnumerable has no element type, so the attribute
        // is beneficial even when the member type is sealed.
        && (!type.IsSealed || !IsGenericEnumerable(type));

    [Pure]
    private static bool IsEnumerable(ITypeSymbol type)
        => type is { OriginalDefinition.SpecialType: SpecialType.System_Collections_IEnumerable }
        || type.AllInterfaces.Any(i => i.OriginalDefinition.SpecialType == SpecialType.System_Collections_IEnumerable);

    [Pure]
    private static bool IsGenericEnumerable(ITypeSymbol type)
        => type.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T
        || type.AllInterfaces.Any(i => i.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T);

    [Pure]
    private static bool ValidatesAsArray(AttributeDecoration attr)
        => attr.Symbol.Is(SystemType.Qowaiv.Validation.DataAnnotations.ValidatesAsArrayAttribute);
}
