using Qowaiv.Security.Claims;
using System.Security.Claims;

namespace Security.Claims.ClaimCollection_specs;

public class With_logic
{
    [Test]
    public void deconstructs_type_and_value()
    {
        var (type, value) = new EmailClaim(Svo.EmailAddress);
        type.Should().Be("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress");
        value.Should().Be(Svo.EmailAddress);
    }
}

public class Creates
{
    [Test]
    public void preserves_order_and_duplicates()
    {
        ClaimCollection collection =
        [
            new Claim("a", "first"),
            new Claim("b", "second"),
            new Claim("a", "first"),
        ];

        collection.Select(claim => claim.Value).Should().Equal("first", "second", "first");
    }

    [Test]
    public void ignores_null_claims()
    {
        Claim?[] items = [null, new Claim("a", "first"), null];
        ClaimCollection collection = ClaimCollection.New(items);

        collection.Count.Should().Be(1);
        collection[0].Value.Should().Be("first");
    }

    [Test]
    public void uses_global_converter_by_default()
    {
        ClaimCollection collection = [new Claim("email", "info@qowaiv.org")];
        collection.Single().Should().BeOfType<EmailClaim>();
    }

    [Test]
    public void uses_specified_converter()
    {
        var converter = CreateConverter();
        ClaimCollection collection = [with(converter), new Claim("custom", "42")];

        collection.Single().Should().BeOfType<CustomClaim>();
    }

    [Test]
    public void New_uses_specified_converter()
        => ClaimCollection.New(CreateConverter(), new Claim("custom", "42"))
            .Single().Should().BeOfType<CustomClaim>();

    private static ClaimConverter CreateConverter()
        => new ClaimConverter().AddRange(typeof(CustomClaim));

    [ClaimType("custom")]
    private sealed class CustomClaim(Claim claim) : Claim<int>(claim)
    {
        protected override bool TryConvert(out int value) => int.TryParse(Raw, out value);
    }
}

public class Adds
{
    private readonly ClaimCollection Collection =
    [
        new Claim("a", "first"),
        new Claim("b", "second"),
    ];

    [Test]
    public void Add_returns_new_collection()
    {
        var added = Collection.Add(new Claim("a", "last"));

        Collection.Count.Should().Be(2);
        added.Count.Should().Be(3);
        added[2].Value.Should().Be("last");
    }

    [Test]
    public void Add_ignores_null()
    {
        var added = Collection.Add(null);
        added.Count.Should().Be(Collection.Count);
        added[0].Should().BeSameAs(Collection[0]);
    }

    [Test]
    public void AddRange_returns_new_collection()
    {
        var added = Collection.AddRange(new Claim("c", "third"), (Claim?)null, new Claim("d", "fourth"));

        added.Select(claim => claim.Value).Should().Equal("first", "second", "third", "fourth");
        Collection.Count.Should().Be(2);
    }

    [Test]
    public void AddRange_with_null_returns_same_collection()
    {
        var added = Collection.AddRange(null!);
        added.Count.Should().Be(Collection.Count);
        added[0].Should().BeSameAs(Collection[0]);
    }
}

public class Queries
{
    private readonly ClaimCollection Collection =
    [
        new LocalityClaim(TestCultures.es_EC),
        new EmailClaim("first@qowaiv.org"),
        new EmailClaim("second@qowaiv.org"),
        new DateOfBirthClaim(Svo.Date),
        new EmailClaim("last@qowaiv.org"),
        new LocalityClaim(TestCultures.fr_BE),
        new UnconventionalClaim("42"),
    ];

    [Test]
    public void Finds_first_of_specified_type()
        => Collection.FindFirst<EmailClaim>()!.Raw.Should().Be("first@qowaiv.org");

    [Test]
    public void Finds_last_of_specified_type()
        => Collection.FindLast<EmailClaim>()!.Raw.Should().Be("last@qowaiv.org");

    [Test]
    public void Finds_first_of_base_type()
        => Collection.FindFirst<Claim>().Should().BeSameAs(Collection[0]);

    [Test]
    public void Finds_none_if_first_not_present()
        => Collection.FindFirst<PostalCodeClaim>().Should().BeNull();

    [Test]
    public void Finds_none_if_last_not_present()
        => Collection.FindLast<PostalCodeClaim>().Should().BeNull();

    [Test]
    public void Finds_without_ClaimInfo_when_already_typed()
        => Collection.FindFirst<UnconventionalClaim>()!.Value.Should().Be("42");

    [Test]
    public void Finds_none_without_ClaimInfo_when_not_typed()
    {
        ClaimCollection collection = [.. Collection.Take(Collection.Count -1), new Claim("unconventional", "42")];
        collection.OfType<UnconventionalClaim>().Should().BeEmpty();
    }

    private sealed class UnconventionalClaim(string value) : Claim("unconventional", value);
}

public class Collection_interface
{
    private readonly ClaimCollection Collection = [new Claim("a", "first")];

    [Test]
    public void is_read_only()
        => ((ICollection<Claim>)Collection).IsReadOnly.Should().BeTrue();

    [Test]
    public void Contains()
        => ((ICollection<Claim>)Collection).Contains(Collection[0]).Should().BeTrue();

    [Test]
    public void CopyTo()
    {
        Claim[] array = [default!, default!];
        ((ICollection<Claim>)Collection).CopyTo(array, 1);

        array[0].Should().BeNull();
        array[1].Should().Be(Collection[0]);
    }

    [Test]
    public void enumerates()
        => Collection.Should().ContainSingle();

    [Test]
    public void mutating_members_throw()
    {
        var mutable = (ICollection<Claim>)Collection;
        mutable.Invoking(subject => subject.Add(new Claim("b", "second"))).Should().Throw<NotSupportedException>();
        mutable.Invoking(subject => subject.Clear()).Should().Throw<NotSupportedException>();
        mutable.Invoking(subject => subject.Remove(Collection[0])).Should().Throw<NotSupportedException>();
    }

    [Test]
    public void index_out_of_range()
        => new ClaimCollection().Invoking(collection => _ = collection[0])
            .Should().Throw<IndexOutOfRangeException>();
}
