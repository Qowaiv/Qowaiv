namespace Qowaiv.CodeAnalysis.CodeFixes;

[ExportCodeFixProvider(LanguageNames.CSharp)]
public sealed class RemoveValidatesAsArrayAttribute() : CodeFix(Rule.UseValidatesAsArrayOnBeneficialMembers.Id)
{
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (await context.ChangeDocumentContext() is { Node: { } node } document
            && node.AncestorsAndSelf().OfType<AttributeSyntax>().FirstOrDefault() is { Parent: AttributeListSyntax list } attr)
        {
            document.RegisterFix("Remove [ValidatesAsArray]", context, c => Change(attr, list, c));
        }
    }

    private static Task<Document> Change(AttributeSyntax attr, AttributeListSyntax list, ChangeDocumentContext context)
    {
        return list.Attributes.Count is 1
            ? Single()
            : Multiple();

        Task<Document> Multiple()
            => list.RemoveNode(attr, SyntaxRemoveOptions.KeepNoTrivia) is { } updated
                ? context.ReplaceNode(list, updated)
                : Task.FromResult(context.Document);

        Task<Document> Single()
        {
            var root = context.Root.RemoveNode(list, SyntaxRemoveOptions.KeepNoTrivia)!;

            // The removed list owned the indentation/newline trivia; give it to the next token.
            if (list.GetLastToken().GetNextToken() is { RawKind: not 0 } next
                && root.FindToken(next.FullSpan.Start - list.FullSpan.Length) is { RawKind: not 0 } token)
            {
                root = root.ReplaceToken(token, token.WithLeadingTrivia(list.GetLeadingTrivia()));
            }

            return Task.FromResult(context.Document.WithSyntaxRoot(root));
        }
    }
}
