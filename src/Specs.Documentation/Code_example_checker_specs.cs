namespace Code_example_checker_specs;

public class Reports
{
    [Test]
    public void obsolete_members()
        => CodeExampleChecker.Check("var promise = Result.For(17).AsTask();")
        .Should().ContainSingle().Which.Diagnostic.Id.Should().Be("CS0618");

    [Test]
    public void members_that_do_not_exist_with_similar_ones()
        => CodeExampleChecker.Check("using (Clock.SetTimeForCurrentThread(() => new DateTime(2017, 06, 11))) { }")
        .Should().ContainSingle().Which.Hint.Should().StartWith("Members of Clock with a similar name: SetTimeForCurrentContext,");

    [Test]
    public void obsolete_overloads()
        => CodeExampleChecker.Check("var p = 3.14.Percent();")
        .Should().ContainSingle().Which.Diagnostic.GetMessage(CultureInfo.InvariantCulture)
        .Should().Be("'Humanize.extension(double).Percent()' is obsolete: 'Use decimals instead.'");

    [Test]
    public void extension_methods_used_on_another_type()
        => CodeExampleChecker.Check("var p = 17L.Percent();")
        .Should().ContainSingle().Which.Hint.Should().Be("Qowaiv defines Percent() for: decimal, int.");

    [Test]
    public void unmet_constraints()
        => CodeExampleChecker.Check("""
            public sealed class Entry : Aggregate<Entry, Guid>
            {
                public Entry(Guid id) : base(id, Qowaiv.Validation.Abstractions.Validator.Empty<Entry>()) { }
            }
            """)
        .Should().ContainSingle().Which.Diagnostic.Id.Should().Be("CS0310");

    [Test]
    public void arguments_that_do_not_fit()
        => CodeExampleChecker.Check("var rounded = 23.5m.Round(DecimalRounding.TowardsZero);")
        .Should().ContainSingle().Which.Hint.Should().StartWith("Available: ").And.Contain("DecimalRounding");

    [Test]
    public void operators_that_do_not_exist()
        => CodeExampleChecker.Check("var sum = new Date(2017, 06, 11) + new Date(2017, 06, 12);")
        .Should().ContainSingle().Which.Diagnostic.Id.Should().Be("CS0019");

    [Test]
    public void conversions_that_do_not_exist()
        => CodeExampleChecker.Check("Percentage p = 0.0314m;")
        .Should().ContainSingle().Which.Diagnostic.Id.Should().Be("CS0266");

    [Test]
    public void attributes_without_suffix_as_type_argument()
        => CodeExampleChecker.Check("""
            public class Model
            {
                [Items<Mandatory>]
                public string[] Codes { get; init; } = [];
            }
            """)
        .Should().ContainSingle().Which.Hint.Should().StartWith("Did you mean MandatoryAttribute?");

    [Test]
    public void missing_attribute_arguments()
        => CodeExampleChecker.Check("""
            public sealed class Model
            {
                [PrimitiveRequired]
                public Guid Id { get; init; }
            }
            """)
        .Should().ContainSingle().Which.Diagnostic.Id.Should().Be("CS7036");

    [Test]
    public void missing_arguments()
        => CodeExampleChecker.Check("var p = Percentage.Parse();")
        .Should().ContainSingle().Which.Diagnostic.Id.Should().Be("CS1501");
}

public class Ignores
{
    [Test]
    public void names_the_example_makes_up()
        => CodeExampleChecker.Check("""
            Result<MyModel> result = Validate(model);
            IValidator<MyModel> validator = Validator.Empty<MyModel>();
            var details = GetModel().Act(m => FetchDetails(m));
            """)
        .Should().BeEmpty();

    [Test]
    public void arguments_left_to_the_reader()
        => CodeExampleChecker.Check("var p = Percentage.Parse(/* text */);")
        .Should().BeEmpty();

    [Test]
    public void syntax_of_fragments()
        => CodeExampleChecker.Check("""
            Result[] results = [..];
            var total = ...;
            """)
        .Should().BeEmpty();

    [Test]
    public void obsolete_members_of_its_own()
        => CodeExampleChecker.Check("""
            var old = new Old();

            [Obsolete("Use something else.")]
            public class Old { }
            """)
        .Should().BeEmpty();

    [Test]
    public void code_that_compiles()
        => CodeExampleChecker.Check("""
            var p = 3.14m.Percent();
            var later = new DateTime(2017, 06, 11).Add(DateSpan.FromDays(3));
            Result<int> result = Result.For(17).Act(i => Result.For(i + 1));
            """)
        .Should().BeEmpty();
}

public class Finds
{
    private const string Page = """
        # Title

        ``` C#
        var p = 3.14m.Percent();
        ```

        ```json
        { "percentage": "3.14%" }
        ```

        <!-- snippet: skip, does not compile on purpose -->

        ~~~csharp
        var id = Uuid.Parse();
        ~~~

        1. In a list:
           ```cs
           var amount = 42.Amount();
           ```
        """;

    [Test]
    public void csharp_blocks_with_the_line_of_their_fence()
        => Markdown.CodeExamples("docs/page.md", Page).Should().BeEquivalentTo(
        [
            new CodeExample("docs/page.md", 3, "var p = 3.14m.Percent();", false),
            new CodeExample("docs/page.md", 13, "var id = Uuid.Parse();", true),
            new CodeExample("docs/page.md", 18, "var amount = 42.Amount();", false),
        ]);

    [Test]
    public void blocks_marked_to_skip_only_directly_below_the_marker()
        => Markdown.CodeExamples("docs/page.md", """
            <!-- snippet: skip -->
            Some text.

            ``` C#
            var p = 3.14m.Percent();
            ```
            """)
        .Should().ContainSingle().Which.Skip.Should().BeFalse();
}

public class Explains
{
    [Test]
    public void where_what_and_how_to_fix()
    {
        var example = new CodeExample("docs/svo/Percentage.md", 9, "var a = 1;\n    var p = 17L.Percent();", false);

        var report = Report.Describe(example, CodeExampleChecker.Check(example.Code));

        report.Should().Be("""
            The C# example in docs/svo/Percentage.md at line 9 no longer compiles against the current code.

              line 11: var p = 17L.Percent();
                               ^^^
              CS1929: 'long' does not contain a definition for 'Percent' and the best extension method overload 'Humanize.extension(int).Percent()' requires a receiver of type 'int'
              Qowaiv defines Percent() for: decimal, int.

            Update the example to the current API: https://github.com/Qowaiv/Qowaiv/blob/main/docs/svo/Percentage.md?plain=1#L9
            If it is not meant to compile, put <!-- snippet: skip --> on the line above its opening fence.

            """.ReplaceLineEndings());
    }
}
