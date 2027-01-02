namespace Specs.TestTools;

/// <summary>The Markdown files of the repository that are checked.</summary>
public static class Repository
{
    /// <summary>The folders with projects whose READMEs are checked.</summary>
    private static readonly string[] ProjectFolders = ["analyzers", "example", "src", "tools"];

    /// <summary>The root of the repository: the folder with qowaiv.slnx.</summary>
    public static DirectoryInfo Root { get; } = FindRoot();

    /// <summary>The root README, the pages of docs/, and the READMEs of the projects.</summary>
    public static IEnumerable<FileInfo> MarkdownFiles()
    {
        IEnumerable<FileInfo> files =
        [
            new(Path.Combine(Root.FullName, "README.md")),
            .. Root.EnumerateDirectories("docs").SelectMany(d => d.EnumerateFiles("*.md", SearchOption.AllDirectories)),
            .. ProjectFolders
                .SelectMany(Root.EnumerateDirectories)
                .SelectMany(d => d.EnumerateFiles("README.md", SearchOption.AllDirectories)),
        ];

        return files
            .Where(f => f.Exists && !IsBuildOutput(f))
            .OrderBy(Relative, StringComparer.Ordinal);
    }

    /// <summary>The C# code blocks of <see cref="MarkdownFiles"/>, as TUnit data source.</summary>
    public static IEnumerable<Func<CodeExample>> CodeExamples() => MarkdownFiles()
        .SelectMany(f => Markdown.CodeExamples(Relative(f), File.ReadAllText(f.FullName)))
        .Select(example => (Func<CodeExample>)(() => example));

    /// <summary>The path relative to the root, with forward slashes.</summary>
    public static string Relative(FileInfo file)
        => Path.GetRelativePath(Root.FullName, file.FullName).Replace('\\', '/');

    private static bool IsBuildOutput(FileInfo file)
        => Relative(file).Split('/') is var parts
        && (parts.Contains("bin") || parts.Contains("obj"));

    private static DirectoryInfo FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is { }; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "qowaiv.slnx"))) return dir;
        }
        throw new DirectoryNotFoundException($"No folder with qowaiv.slnx found above {AppContext.BaseDirectory}.");
    }
}
