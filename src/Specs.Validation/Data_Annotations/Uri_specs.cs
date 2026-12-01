using Qowaiv.Validation.DataAnnotations;

namespace Data_annotations.Uri_specs;

public class Validates_uri_properties
{
    [Test]
    [Arguments("relative/path", UriKind.Relative)]
    [Arguments("", UriKind.Relative)]
    [Arguments("https://qowaiv.org", UriKind.Absolute)]
    public void without_reading_uri_internals(string value, UriKind kind)
        => new AnnotatedModelValidator<Settings>()
        .Validate(new Settings { BaseUri = new Uri(value, kind) })
        .Should().BeValid().WithoutMessages();

    [Test]
    public void while_still_requiring_a_mandatory_uri()
        => new AnnotatedModelValidator<Settings>()
        .Validate(new Settings { BaseUri = null })
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The BaseUri field is required.", "BaseUri"));

    private sealed class Settings
    {
        [Mandatory]
        public Uri? BaseUri { get; init; } = new("relative/path", UriKind.Relative);
    }
}
