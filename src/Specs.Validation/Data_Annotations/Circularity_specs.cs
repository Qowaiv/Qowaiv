using Qowaiv.Validation.DataAnnotations;

namespace Data_annotations.Circularity_specs;

/// <remarks>
/// Models that (potentially) contain a circular structure keep track of the
/// instances validated, so that the validation terminates.
/// </remarks>
public class Validates_each_instance_once_for_models
{
    [Test]
    public void with_only_sealed_members_that_are_circular()
    {
        var first = new Node { Value = 42 };
        first.Next = new Node { Value = 17, Next = first };

        first.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Next.Value"));
    }

    [Test]
    public void with_only_sealed_members_that_refer_to_each_other()
    {
        var parent = new Parent();
        parent.Child = new Child { Value = 17, Parent = parent };

        parent.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Child.Value"));
    }

    [Test]
    public void with_only_sealed_members_that_are_circular_via_an_array()
    {
        var player = new Player { Number = 17 };
        var team = new Team { Players = [player, player] };
        player.Team = team;

        team.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Number field is not allowed.", "Players[0].Number"));
    }

    [Test]
    public void with_only_sealed_members_that_are_circular_via_a_struct()
    {
        var holder = new Holder { Value = 17 };
        holder.Wrapper = new Wrapper { Holder = holder };

        holder.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Value"));
    }

    [Test]
    public void containing_a_circular_model()
    {
        var node = new Node { Value = 17 };
        node.Next = node;

        new Container { Node = node }.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Node.Value"));
    }

    [Test]
    public void with_a_not_sealed_member_that_does_not_define_circularity()
    {
        var root = new Root();
        root.Leaf = new Derived { Value = 17, Root = root };

        root.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Leaf.Value"));
    }

    [Test]
    public void deriving_from_a_not_sealed_model_that_does_not_define_circularity()
    {
        var address = new Address();
        var shipment = new ReturnShipment { From = address, To = address };
        shipment.Original = shipment;

        new AnnotatedModelValidator<Shipment>().Validate(shipment)
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Street field is required.", "From.Street"),
                ValidationMessage.Error("The Street field is required.", "To.Street"));
    }

    [Test]
    public void with_a_not_sealed_collection()
    {
        var address = new Address();

        new Delivery { From = address, To = address }.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Street field is required.", "From.Street"),
                ValidationMessage.Error("The Street field is required.", "To.Street"));
    }

    [Test]
    public void that_are_lists_of_circular_items()
    {
        var node = new Node { Value = 17 };
        node.Next = node;

        AnnotatedModelValidator.Validate<List<Node>>([node, node])
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "[0].Value"));
    }
}

/// <remarks>
/// Models that can not contain a circular structure do not keep track of
/// the instances validated, so an instance referenced multiple times is
/// validated for each of its references.
/// </remarks>
public class Validates_shared_instances_per_reference_for_models
{
    [Test]
    public void with_only_sealed_members_that_are_not_circular()
    {
        var address = new Address();

        new Order { Billing = address, Shipping = address }.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Street field is required.", "Billing.Street"),
                ValidationMessage.Error("The Street field is required.", "Shipping.Street"));
    }

    [Test]
    public void with_an_array_of_sealed_items()
    {
        var item = new Item { Value = 17 };

        new Basket { Items = [item, item] }.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The value of the Value field is not allowed.", "Items[0].Value"),
                ValidationMessage.Error("The value of the Value field is not allowed.", "Items[1].Value"));
    }

    [Test]
    public void that_are_arrays_of_sealed_items()
    {
        var item = new Item { Value = 17 };

        AnnotatedModelValidator.Validate<Item[]>([item, item])
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The value of the Value field is not allowed.", "[0].Value"),
                ValidationMessage.Error("The value of the Value field is not allowed.", "[1].Value"));
    }

    [Test]
    public void that_are_lists_of_sealed_items()
    {
        var item = new Item { Value = 17 };

        AnnotatedModelValidator.Validate<List<Item>>([item, item])
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The value of the Value field is not allowed.", "[0].Value"),
                ValidationMessage.Error("The value of the Value field is not allowed.", "[1].Value"));
    }

    [Test]
    public void that_are_not_sealed_but_do_not_define_circularity()
    {
        var address = new Address();

        new Shipment { From = address, To = address }.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Street field is required.", "From.Street"),
                ValidationMessage.Error("The Street field is required.", "To.Street"));
    }

    [Test]
    public void that_skip_the_validation_of_their_back_reference()
    {
        var book = new Book();
        var library = new Library { Books = [book, book] };
        book.Library = library;

        library.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Title field is required.", "Books[0].Title"),
                ValidationMessage.Error("The Title field is required.", "Books[1].Title"));
    }

    [Test]
    public void that_refer_to_a_type_that_skips_validation()
    {
        var address = new Address();
        var letter = new Letter { From = address, To = address };
        letter.Envelope = new Envelope { Letter = letter };

        letter.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Street field is required.", "From.Street"),
                ValidationMessage.Error("The Street field is required.", "To.Street"));
    }
}

file sealed class Node
{
    [Allowed<int>(42)]
    public int Value { get; init; }

    public Node? Next { get; set; }
}

file sealed class Parent
{
    public Child? Child { get; set; }
}

file sealed class Child
{
    [Allowed<int>(42)]
    public int Value { get; init; }

    public Parent? Parent { get; init; }
}

file sealed class Team
{
    public Player[] Players { get; init; } = [];
}

file sealed class Player
{
    [Allowed<int>(42)]
    public int Number { get; init; }

    public Team? Team { get; set; }
}

file sealed class Holder
{
    [Allowed<int>(42)]
    public int Value { get; init; }

    public Wrapper Wrapper { get; set; }
}

file readonly struct Wrapper
{
    public Holder? Holder { get; init; }
}

file sealed class Container
{
    public Node? Node { get; init; }
}

file sealed class Root
{
    public Base? Leaf { get; set; }
}

file class Base
{
    [Allowed<int>(42)]
    public int Value { get; init; }
}

file sealed class Derived : Base
{
    public Root? Root { get; init; }
}

file sealed class Address
{
    [Mandatory]
    public string? Street { get; init; }
}

file sealed class Order
{
    public Address? Billing { get; init; }

    public Address? Shipping { get; init; }
}

file class Shipment
{
    public Address? From { get; init; }

    public Address? To { get; init; }
}

file sealed class ReturnShipment : Shipment
{
    public Shipment? Original { get; set; }
}

file sealed class Delivery
{
    public Address? From { get; init; }

    public Address? To { get; init; }

    public List<Address>? Stops { get; init; }
}

file sealed class Basket
{
    public Item[] Items { get; init; } = [];
}

file sealed class Item
{
    [Allowed<int>(42)]
    public int Value { get; init; }
}

file sealed class Library
{
    public Book[] Books { get; init; } = [];
}

file sealed class Book
{
    [Mandatory]
    public string? Title { get; init; }

    [SkipValidation("Back reference.")]
    public Library? Library { get; set; }
}

file sealed class Letter
{
    public Address? From { get; init; }

    public Address? To { get; init; }

    public Envelope? Envelope { get; set; }
}

[SkipValidation("Only refers back to the letter.")]
file sealed class Envelope
{
    public Letter? Letter { get; init; }
}
