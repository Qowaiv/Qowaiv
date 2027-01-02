namespace Specs.TestTools;

/// <summary>Finds the C# code blocks of a Markdown file.</summary>
public static partial class Markdown
{
    /// <summary>The marker that excludes the code block below it from being compiled.</summary>
    public const string SkipMarker = "<!-- snippet: skip -->";

    private static readonly string[] CSharp = ["c#", "csharp", "cs"];

    /// <summary>Gets the fenced C# code blocks of the Markdown text.</summary>
    /// <param name="path">The path to report the blocks with.</param>
    /// <param name="markdown">The Markdown text.</param>
    public static IEnumerable<CodeExample> CodeExamples(string path, string markdown)
    {
        var lines = markdown.Replace("\r\n", "\n").Split('\n');

        var i = 0;
        while (i < lines.Length)
        {
            if (Fence().Match(lines[i]) is not { Success: true } open)
            {
                i++;
                continue;
            }

            var start = i++;
            var indent = open.Groups["indent"].Length;
            var fence = open.Groups["fence"].Value;
            var code = new List<string>();

            while (i < lines.Length && !Closes(lines[i], fence))
            {
                code.Add(Unindent(lines[i++], indent));
            }
            i++;

            if (CSharp.Contains(open.Groups["info"].Value.ToLowerInvariant()))
            {
                yield return new(path, start + 1, string.Join('\n', code), MarkedToSkip(lines, start));
            }
        }
    }

    private static bool Closes(string line, string fence)
        => Fence().Match(line) is { Success: true } close
        && close.Groups["info"].Length == 0
        && close.Groups["fence"].Value[0] == fence[0]
        && close.Groups["fence"].Length >= fence.Length
        && close.Groups["rest"].Value.Trim().Length == 0;

    private static string Unindent(string line, int indent)
    {
        var spaces = line.Length - line.TrimStart(' ').Length;
        return line[Math.Min(spaces, indent)..];
    }

    /// <summary>The marker is the last line with text above the opening fence.</summary>
    private static bool MarkedToSkip(string[] lines, int fence)
    {
        for (var i = fence - 1; i >= 0; i--)
        {
            if (lines[i].Trim().Length == 0) continue;
            return Skip().IsMatch(lines[i]);
        }
        return false;
    }

    [GeneratedRegex(@"^(?<indent> *)(?<fence>`{3,}|~{3,}) *(?<info>[^\s`]*)(?<rest>.*)$")]
    private static partial Regex Fence();

    [GeneratedRegex(@"^\s*<!--\s*snippet:\s*skip\b[^>]*-->\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex Skip();
}
