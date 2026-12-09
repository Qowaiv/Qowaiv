using Qowaiv.Validation.DataAnnotations;

namespace Data_annotations.ValidatesAsArray_specs;

public class Validates_members_as_arrays
{
    [Test]
    public void validating_shared_items_of_a_list_per_reference()
    {
        var item = new Item { Value = 17 };

        new CollectionModel { Items = [item, item] }.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The value of the Value field is not allowed.", "Items[0].Value"),
                ValidationMessage.Error("The value of the Value field is not allowed.", "Items[1].Value"));
    }

    [Test]
    public void validating_shared_items_of_an_enumerable_per_reference()
    {
        var item = new Item { Value = 17 };

        new EnumerableModel { Items = [item, item] }.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The value of the Value field is not allowed.", "Items[0].Value"),
                ValidationMessage.Error("The value of the Value field is not allowed.", "Items[1].Value"));
    }

    [Test]
    public void validating_shared_items_of_an_untyped_collection_per_reference()
    {
        var item = new Item { Value = 17 };

        new UntypedCollectionModel(new UntypedItems(item, item)).ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The value of the Value field is not allowed.", "Items[0].Value"),
                ValidationMessage.Error("The value of the Value field is not allowed.", "Items[1].Value"));
    }

    [Test]
    public void tracking_circular_items_of_a_collection()
    {
        var node = new Node { Value = 17 };
        node.Next = node;

        new CircularCollectionModel { Nodes = [node, node] }.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Nodes[0].Value"));
    }
}

file sealed class CollectionModel
{
    [ValidatesAsArray]
    public IList<Item> Items { get; init; } = [];
}

file sealed class EnumerableModel
{
    [ValidatesAsArray]
    public IEnumerable<Item> Items { get; init; } = [];
}

file sealed class UntypedCollectionModel(UntypedItems items)
{
    [ValidatesAsArray]
    public UntypedItems Items { get; init; } = items;
}

file sealed class UntypedItems(params Item[] items) : IEnumerable
{
    public IEnumerator GetEnumerator() => items.GetEnumerator();
}

file sealed class CircularCollectionModel
{
    [ValidatesAsArray]
    public ICollection<Node> Nodes { get; init; } = [];
}

file sealed class Item
{
    [Allowed<int>(42)]
    public int Value { get; init; }
}

file sealed class Node
{
    [Allowed<int>(42)]
    public int Value { get; init; }

    public Node? Next { get; set; }
}
