using Qowaiv.DomainModel;
using Qowaiv.Validation.DataAnnotations;
using TUnit.Core.Executors;
using ValidationMessage = Qowaiv.Validation.DataAnnotations.ValidationMessage;

namespace Valdation_specs;

public class Can_be_validated_with_data_annotations
{
    [Test]
    [Culture("en-GB")]
    public void as_a_model()
        => new Order()
        .ValidateWith(new AnnotatedModelValidator<Order>())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The Name field is required.", "Name"));

    [Test]
    [Culture("en-GB")]
    public void on_applying_an_event()
        => new Order().Rename(name: null)
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The Name field is required.", "Name"));

    [Test]
    public void and_accepts_valid_events()
        => new Order().Rename("Data annotations")
        .Should().BeValid().WithoutMessages();
}

internal sealed class Order() : Aggregate<Order, Uuid>(Uuid.NewUuid(), new AnnotatedModelValidator<Order>())
{
    [Mandatory]
    public string? Name { get; private set; }

    public Result<Order> Rename(string? name) => ApplyEvent(new NameChanged(name));

    internal void When(NameChanged @event) => Name = @event.Name;
}

internal sealed record NameChanged(string? Name);
