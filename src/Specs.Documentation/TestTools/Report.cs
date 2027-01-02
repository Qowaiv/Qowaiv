namespace Specs.TestTools;

/// <summary>Describes the findings of a code example for whoever has to update it.</summary>
public static class Report
{
    /// <summary>Where the files of the repository can be viewed.</summary>
    public const string Source = "https://github.com/Qowaiv/Qowaiv/blob/main/";

    /// <summary>Describes the findings: the file, the lines, what the compiler says, and how to proceed.</summary>
    public static string Describe(CodeExample example, IReadOnlyList<Finding> findings)
    {
        var lines = example.Code.Split('\n');
        var text = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"The C# example in {example.Path} at line {example.Line} no longer compiles against the current code.");

        foreach (var finding in findings.OrderBy(f => f.Diagnostic.Location.SourceSpan.Start))
        {
            var span = finding.Diagnostic.Location.GetLineSpan();
            var line = span.StartLinePosition.Line;
            var code = line < lines.Length ? lines[line] : string.Empty;
            var indent = code.Length - code.TrimStart().Length;
            var start = Math.Max(0, span.StartLinePosition.Character - indent);
            var end = span.EndLinePosition.Line == line ? span.EndLinePosition.Character - indent : code.Length - indent;
            var prefix = $"  line {example.MarkdownLine(line)}: ";

            text.AppendLine()
                .Append(prefix).AppendLine(code.Trim())
                .Append(' ', prefix.Length + start).AppendLine(new string('^', Math.Max(1, end - start)))
                .AppendLine(CultureInfo.InvariantCulture, $"  {finding.Diagnostic.Id}: {finding.Diagnostic.GetMessage(CultureInfo.InvariantCulture)}");

            if (finding.Hint is { } hint) text.Append("  ").AppendLine(hint);
        }

        return text
            .AppendLine()
            .AppendLine(CultureInfo.InvariantCulture, $"Update the example to the current API: {Source}{example.Path}?plain=1#L{example.Line}")
            .AppendLine(CultureInfo.InvariantCulture, $"If it is not meant to compile, put {Markdown.SkipMarker} on the line above its opening fence.")
            .ToString();
    }
}
