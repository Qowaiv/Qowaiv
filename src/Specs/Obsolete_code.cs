using Qowaiv.Customization;

namespace Obsolete_code;

[Obsolete("Will be dropped when the next major version is released.")]
public class Will_be_dropped
{
    [Test]
    public void double_Amount_humanizer()
        => 12.00.Amount().Should().NotBe(0.Amount());

    [Test]
    public void double_Percent_humanizer()
        => 12.00m.Percent().Should().NotBe(0m.Percent());

    [Test]
    public void Hash_WithoutRandomizer()
        => true.Invoking(_ => Hash.WithoutRandomizer())
            .Should().Throw<NotSupportedException>();
}

[Obsolete("Will become private when the next major version is released.")]
public class Will_become_private { }

public class Will_seal
{
    [Test]
    public void _0_types()
    {
        var decorated = typeof(Date).Assembly.GetTypes()
        .Where(tp => tp.GetCustomAttributes<WillBeSealedAttribute>().Any())
        .OrderBy(tp => tp.FullName);

        decorated.Should().BeEmpty();
    }
}

// Uses the parameter names that trigger SA1315 (they do not match the inherited
// names). Renaming them is a breaking change, so it has to wait for the next
// major version. Once renamed, these specs no longer compile, which is the
// reminder to update them.
public class Will_rename_parameters
{
    [Test]
    public void StringIdBehavior_ToByteArray()
        => new StringIdBehavior().ToByteArray(value: "Qowaiv").Should().NotBeEmpty();

    [Test]
    public void UuidBehavior_ToByteArray()
        => new UuidBehavior().ToByteArray(obj: Uuid.Next()).Should().NotBeEmpty();

    [Test]
    public void UuidBehavior_TryTransform()
    {
        var succeeded = new UuidBehavior()
            .TryTransform(str: Uuid.Next().ToString(), formatProvider: null, id: out var uuid);

        succeeded.Should().BeTrue();
        uuid.Should().NotBe(Uuid.Empty);
    }

    [Test]
    public void GuidBehavior_ToByteArray()
        => new GuidBehavior().ToByteArray(obj: Guid.NewGuid()).Should().NotBeEmpty();

    [Test]
    public void GuidBehavior_TryTransform()
    {
        var succeeded = new GuidBehavior()
            .TryTransform(str: Guid.NewGuid().ToString(), formatProvider: null, id: out var guid);

        succeeded.Should().BeTrue();
        guid.Should().NotBe(Guid.Empty);
    }

    [Test]
    public void Int32IdBehavior_TryTransform()
    {
        var succeeded = new Int32IdBehavior()
            .TryTransform(str: "42", formatProvider: null, id: out var number);

        succeeded.Should().BeTrue();
        number.Should().Be(42);
    }

    [Test]
    public void Int64IdBehavior_TryTransform()
    {
        var succeeded = new Int64IdBehavior()
            .TryTransform(str: "42", formatProvider: null, id: out var number);

        succeeded.Should().BeTrue();
        number.Should().Be(42L);
    }

    [Test]
    public void Amount_Max()
        => Amount.Max(val1: 17m.Amount(), val2: 42m.Amount()).Should().Be(42m.Amount());

    [Test]
    public void Amount_Min()
        => Amount.Min(val1: 17m.Amount(), val2: 42m.Amount()).Should().Be(17m.Amount());

    [Test]
    public void Percentage_Max()
        => Percentage.Max(val1: 17m.Percent(), val2: 42m.Percent()).Should().Be(42m.Percent());

    [Test]
    public void Percentage_Min()
        => Percentage.Min(val1: 17m.Percent(), val2: 42m.Percent()).Should().Be(17m.Percent());
}
