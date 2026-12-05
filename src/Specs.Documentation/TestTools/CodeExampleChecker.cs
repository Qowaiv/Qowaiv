namespace Specs.TestTools;

/// <summary>A compiler diagnostic that shows a code example is out of date.</summary>
/// <param name="Diagnostic">The diagnostic.</param>
/// <param name="Hint">What could help to update the example, if known.</param>
public sealed record Finding(Diagnostic Diagnostic, string? Hint);

/// <summary>Finds the errors in a code example that show it uses Qowaiv's API in a way that no longer works.</summary>
/// <remarks>
/// Examples are fragments: they use names they never declare (<c>model</c>,
/// <c>GetModel()</c>, <c>MyModel</c>) and syntax like <c>/* ... */</c>. So not
/// every compiler error counts:
/// * a use of an obsolete member of a referenced assembly always counts;
/// * an error counts if it involves a Qowaiv type or member, and no type the
///   example made up;
/// * syntax errors, and errors on a bare name (a name not preceded by <c>X.</c>),
///   do not count: that name is most likely one the example made up;
/// * a call with only a comment between its parentheses, as in
///   <c>Scan(/* assembly to scan */)</c>, leaves its arguments to the reader.
/// </remarks>
public static class CodeExampleChecker
{
    private static readonly string[] Obsolete = ["CS0612", "CS0618", "CS0619"];

    /// <summary>
    /// CS0103/CS0246: a name that does not exist, as the example made it up.
    /// CS0201: an expression as statement, as in <c>email.IsIPBased; // true</c>.
    /// </summary>
    private static readonly string[] Ignored = ["CS0103", "CS0201", "CS0246"];

    /// <summary>Unmet constraints on type arguments, also reported on a bare name (<c>Aggregate&lt;Entry, Guid&gt;</c>).</summary>
    private static readonly string[] Constraints = ["CS0310", "CS0311", "CS0312", "CS0313", "CS0314", "CS0315", "CS0452", "CS0453"];
    private static readonly string[] Overloads = ["CS1501", "CS1502", "CS1503", "CS1729", "CS1739", "CS7036"];

    private static readonly SymbolDisplayFormat Signature = new(
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        memberOptions: SymbolDisplayMemberOptions.IncludeParameters,
        parameterOptions: SymbolDisplayParameterOptions.IncludeType
            | SymbolDisplayParameterOptions.IncludeName
            | SymbolDisplayParameterOptions.IncludeParamsRefOut
            | SymbolDisplayParameterOptions.IncludeExtensionThis,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes);

    /// <summary>Compiles the code and returns what shows it is out of date.</summary>
    public static IReadOnlyList<Finding> Check(string code) => Check(ExampleCompiler.Compile(code));

    /// <summary>Returns what shows the compiled example is out of date.</summary>
    public static IReadOnlyList<Finding> Check(CompiledExample example)
    {
        var model = example.Compilation.GetSemanticModel(example.Tree);
        var root = example.Tree.GetRoot();
        var syntax = example.Tree.GetDiagnostics().Select(d => (d.Id, d.Location.SourceSpan)).ToHashSet();
        var findings = new List<Finding>();

        foreach (var diagnostic in example.Diagnostics.Where(d => !syntax.Contains((d.Id, d.Location.SourceSpan))))
        {
            var node = root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true);

            var finding = diagnostic switch
            {
                _ when Obsolete.Contains(diagnostic.Id) => ObsoleteMember(diagnostic, node, model),
                { Severity: DiagnosticSeverity.Error } => Error(diagnostic, node, model),
                _ => null,
            };

            if (finding is { }) findings.Add(finding);
        }
        return findings;
    }

    private static Finding? ObsoleteMember(Diagnostic diagnostic, SyntaxNode node, SemanticModel model)
    {
        var info = model.GetSymbolInfo(node);
        var symbol = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();
        return symbol is { } && !SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, model.Compilation.Assembly)
            ? new(diagnostic, "It still compiles, but will be removed: update the example as the message says.")
            : null;
    }

    private static Finding? Error(Diagnostic diagnostic, SyntaxNode node, SemanticModel model)
    {
        // [Items<Mandatory>] instead of [Items<MandatoryAttribute>].
        if (diagnostic.Id == "CS0246"
            && node is SimpleNameSyntax { Parent: TypeArgumentListSyntax } missing
            && QowaivApi.Type(model.Compilation, missing.Identifier.Text + "Attribute") is { } attribute)
        {
            return new(diagnostic, $"Did you mean {attribute.Name}? The Attribute suffix can only be left out where an attribute is applied.");
        }

        if (Ignored.Contains(diagnostic.Id)) return null;
        if (Overloads.Contains(diagnostic.Id) && LeavesArgumentsToReader(node)) return null;

        // CS1929 is reported on x in x.Name(): the best extension method needs another receiver.
        var subject = diagnostic.Id == "CS1929" && node.Parent is MemberAccessExpressionSyntax access ? access : Subject(node);
        if (subject == node && IsBareName(node) && !Constraints.Contains(diagnostic.Id)) return null;

        var involved = Involved(subject, model).OfType<ISymbol>().Distinct(SymbolEqualityComparer.Default).ToArray();
        return involved switch
        {
            _ when involved.Any(ContainsErrorType) => null,
            _ when involved.Any(QowaivApi.Defines) => new Finding(diagnostic, Hint(diagnostic, subject, model, involved)),
            _ => ExtensionForAnotherType(diagnostic, subject, model),
        };
    }

    /// <summary>A call with no arguments, but a comment between its parentheses: <c>Scan(/* assembly to scan */)</c>.</summary>
    private static bool LeavesArgumentsToReader(SyntaxNode node)
        => node.AncestorsAndSelf().Select(ArgumentList).FirstOrDefault(list => list is { }) is { Arguments.Count: 0 } arguments
        && arguments.OpenParenToken.TrailingTrivia.Concat(arguments.CloseParenToken.LeadingTrivia).Any(IsComment);

    private static ArgumentListSyntax? ArgumentList(SyntaxNode node) => node switch
    {
        InvocationExpressionSyntax invocation => invocation.ArgumentList,
        BaseObjectCreationExpressionSyntax creation => creation.ArgumentList,
        _ => null,
    };

    private static bool IsComment(SyntaxTrivia trivia)
        => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) || trivia.IsKind(SyntaxKind.SingleLineCommentTrivia);

    /// <summary>"14".Percent(), while Qowaiv defines Percent() for decimal and int.</summary>
    private static Finding? ExtensionForAnotherType(Diagnostic diagnostic, SyntaxNode subject, SemanticModel model)
        => diagnostic.Id is "CS1061" or "CS1929" && MemberName(subject) is { } name && ExtensionReceivers(model, name) is { } hint
            ? new(diagnostic, hint)
            : null;

    private static string? ExtensionReceivers(SemanticModel model, string name)
        => QowaivApi.ExtensionReceivers(model.Compilation, name) is { Count: > 0 } receivers
            ? $"Qowaiv defines {name}() for: {string.Join(", ", receivers)}."
            : null;

    private static string? Hint(Diagnostic diagnostic, SyntaxNode subject, SemanticModel model, ISymbol[] involved)
    {
        if (diagnostic.Id is "CS0117" or "CS1061" or "CS1929"
            && MemberName(subject) is { } name
            && Receiver(subject, model) is { } receiver)
        {
            if (QowaivApi.Defines(receiver))
            {
                var similar = QowaivApi.SimilarMembers(receiver, name);
                return similar.Count > 0
                    ? $"Members of {receiver.Name} with a similar name: {string.Join(", ", similar)}."
                    : $"{receiver.Name} has no member named {name}.";
            }
            return ExtensionReceivers(model, name);
        }

        if (Overloads.Contains(diagnostic.Id))
        {
            var overloads = involved
                .Concat(MemberGroup(subject, model))
                .OfType<IMethodSymbol>()
                .Where(QowaivApi.Defines)
                .Select(Display)
                .Distinct(StringComparer.Ordinal)
                .Take(6)
                .ToArray();
            return overloads.Length > 0 ? $"Available: {string.Join("; ", overloads)}." : null;
        }
        return diagnostic.Id == "CS0122" ? "It is not public." : null;
    }

    /// <summary>The node that says what the error is about.</summary>
    private static SyntaxNode Subject(SyntaxNode node) => node.Parent switch
    {
        AttributeSyntax attribute when attribute.Name == node => attribute,
        ObjectCreationExpressionSyntax creation when creation.Type == node => creation,
        TypeArgumentListSyntax { Parent: GenericNameSyntax generic } => generic,
        NameColonSyntax { Parent: ArgumentSyntax argument } => argument,
        LambdaExpressionSyntax lambda when lambda.Body == node => lambda,
        _ => node,
    };

    /// <summary>A name not preceded by <c>X.</c>.</summary>
    private static bool IsBareName(SyntaxNode node) => node is SimpleNameSyntax name && name.Parent switch
    {
        MemberAccessExpressionSyntax access => access.Name != name,
        QualifiedNameSyntax qualified => qualified.Right != name,
        MemberBindingExpressionSyntax => false,
        _ => true,
    };

    /// <summary>The symbols and types the error is about.</summary>
    private static IEnumerable<ISymbol?> Involved(SyntaxNode node, SemanticModel model)
    {
        foreach (var symbol in Symbols(node, model, withType: !IsOperation(node))) yield return symbol;
        foreach (var symbol in MemberGroup(node, model).Where(QowaivApi.Defines)) yield return symbol;

        if (Receiver(node, model) is { } receiver) yield return receiver;

        // A type declaration: an unmet constraint of its base type or interfaces.
        if (node is BaseTypeDeclarationSyntax declaration && model.GetDeclaredSymbol(declaration) is { } declared)
        {
            yield return declared.BaseType;
            foreach (var type in declared.Interfaces) yield return type;
        }

        switch (node)
        {
            case BinaryExpressionSyntax binary:
                yield return model.GetTypeInfo(binary.Left).Type;
                yield return model.GetTypeInfo(binary.Right).Type;
                break;
            case AssignmentExpressionSyntax assignment:
                yield return model.GetTypeInfo(assignment.Left).Type;
                yield return model.GetTypeInfo(assignment.Right).Type;
                break;
            case PrefixUnaryExpressionSyntax prefix:
                yield return model.GetTypeInfo(prefix.Operand).Type;
                break;
            case PostfixUnaryExpressionSyntax postfix:
                yield return model.GetTypeInfo(postfix.Operand).Type;
                break;
            case CastExpressionSyntax cast:
                yield return model.GetTypeInfo(cast.Type).Type;
                yield return model.GetTypeInfo(cast.Expression).Type;
                break;
        }

        // An argument: the method or constructor it is passed to.
        if ((node as ArgumentSyntax ?? node.Parent as ArgumentSyntax)?.Parent?.Parent is { } invoked)
        {
            foreach (var symbol in Symbols(invoked, model, withType: false)) yield return symbol;

            if (invoked is InvocationExpressionSyntax invocation)
            {
                foreach (var symbol in Symbols(invocation.Expression, model, withType: false)) yield return symbol;
                foreach (var symbol in MemberGroup(invocation.Expression, model).Where(QowaivApi.Defines)) yield return symbol;
                yield return Receiver(invocation.Expression, model);
            }
        }
    }

    private static IEnumerable<ISymbol?> Symbols(SyntaxNode node, SemanticModel model, bool withType)
    {
        var info = model.GetSymbolInfo(node);
        yield return info.Symbol;
        foreach (var candidate in info.CandidateSymbols) yield return candidate;

        if (withType)
        {
            var type = model.GetTypeInfo(node);
            yield return type.Type;
            yield return type.ConvertedType;
        }
    }

    /// <summary>The methods with the name of the invoked method, extension methods included.</summary>
    private static ImmutableArray<ISymbol> MemberGroup(SyntaxNode node, SemanticModel model) => node switch
    {
        InvocationExpressionSyntax invocation => model.GetMemberGroup(invocation.Expression),
        ArgumentSyntax { Parent.Parent: InvocationExpressionSyntax invocation } => model.GetMemberGroup(invocation.Expression),
        ExpressionSyntax { Parent: ArgumentSyntax { Parent.Parent: InvocationExpressionSyntax invocation } } => model.GetMemberGroup(invocation.Expression),
        SimpleNameSyntax { Parent: MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax } access } when access.Name == node => model.GetMemberGroup(access),
        MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax } access => model.GetMemberGroup(access),
        _ => [],
    };

    /// <summary>The failing operation: its own type is no input to the error.</summary>
    private static bool IsOperation(SyntaxNode node) => node is BinaryExpressionSyntax
        or AssignmentExpressionSyntax
        or PrefixUnaryExpressionSyntax
        or PostfixUnaryExpressionSyntax
        or InvocationExpressionSyntax
        or BaseObjectCreationExpressionSyntax
        or MemberAccessExpressionSyntax
        or ElementAccessExpressionSyntax
        or SimpleNameSyntax { Parent: MemberAccessExpressionSyntax };

    /// <summary>A method as <c>Type.Name(parameters)</c>, or <c>receiver.Name(parameters)</c> for an extension method.</summary>
    private static string Display(IMethodSymbol method)
    {
        var receiver = method switch
        {
            { ContainingType: { IsExtension: true, ExtensionParameter: { } parameter } } => parameter.Type,
            { IsExtensionMethod: true, ReducedFrom: { } reduced } => reduced.Parameters[0].Type,
            { IsExtensionMethod: true } => method.Parameters[0].Type,
            _ => method.ContainingType,
        };
        var shown = method.IsExtensionMethod && method.ReducedFrom is null ? method.ReduceExtensionMethod(method.Parameters[0].Type) ?? method : method;
        return $"{receiver.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)}.{shown.ToDisplayString(Signature)}";
    }

    /// <summary>The type of <c>x</c> in <c>x.Name</c>, or <c>X</c> itself if it is a type.</summary>
    private static ITypeSymbol? Receiver(SyntaxNode node, SemanticModel model)
    {
        var expression = node switch
        {
            MemberAccessExpressionSyntax access => access.Expression,
            SimpleNameSyntax { Parent: MemberAccessExpressionSyntax access } when access.Name == node => access.Expression,
            _ => null,
        };
        return expression is null
            ? null
            : model.GetTypeInfo(expression).Type ?? model.GetSymbolInfo(expression).Symbol as ITypeSymbol;
    }

    private static string? MemberName(SyntaxNode node) => node switch
    {
        SimpleNameSyntax name => name.Identifier.Text,
        MemberAccessExpressionSyntax access => access.Name.Identifier.Text,
        _ => null,
    };

    private static bool ContainsErrorType(ISymbol symbol) => symbol switch
    {
        IErrorTypeSymbol => true,
        INamedTypeSymbol named => named.TypeArguments.Any(ContainsErrorType),
        IArrayTypeSymbol array => ContainsErrorType(array.ElementType),
        IMethodSymbol method => ContainsErrorType(method.ReturnType)
            || method.Parameters.Any(p => ContainsErrorType(p.Type))
            || method.TypeArguments.Any(ContainsErrorType),
        _ => false,
    };
}
