namespace Code_examples_specs;

public class In_docs_and_READMEs
{
    [Test]
    [MethodDataSource(typeof(Repository), nameof(Repository.CodeExamples))]
    public void compile_against_the_current_code(CodeExample example)
    {
        if (example.Skip) Skip.Test($"Marked with {Markdown.SkipMarker}.");

        var findings = CodeExampleChecker.Check(example.Code);

        if (findings.Count > 0) TUnit.Assertions.Assert.Fail(Report.Describe(example, findings));
    }
}

public class Repository_has
{
    [Test]
    public void code_examples_in_docs_and_READMEs()
    {
        var paths = Repository.CodeExamples().Select(example => example().Path).ToHashSet();
        paths.Should().Contain(["README.md", "docs/svo/Percentage.md", "src/Qowaiv.Validation.Abstractions/README.md"]);
    }
}
