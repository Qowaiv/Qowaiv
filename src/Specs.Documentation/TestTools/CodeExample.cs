namespace Specs.TestTools;

/// <summary>A C# code block in a Markdown file.</summary>
/// <param name="Path">The path of the Markdown file, relative to the repository root.</param>
/// <param name="Line">The line of the opening fence (```), counted from 1.</param>
/// <param name="Code">The code between the fences.</param>
/// <param name="Skip">True if the block is marked with <c>&lt;!-- snippet: skip --&gt;</c>.</param>
public sealed record CodeExample(string Path, int Line, string Code, bool Skip)
{
    /// <summary>The line in the Markdown file of the first line of code.</summary>
    public int FirstCodeLine => Line + 1;

    /// <summary>Gets the line of the code (counted from 0) as it is in the Markdown file.</summary>
    public int MarkdownLine(int codeLine) => FirstCodeLine + codeLine;

    /// <inheritdoc />
    public override string ToString() => $"{Path}:{Line}";
}
