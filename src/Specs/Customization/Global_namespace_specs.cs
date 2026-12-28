namespace Specs.Customization.Global_namespace_specs;

public class ID_with_own_behavior
{
    [Test]
    public void uses_the_behavior()
        => GlobalOddOnlyId.TryCreate(16).Should().Be(null);

    [Test]
    public void creates_valid_values()
        => GlobalOddOnlyId.Create(17).ToString().Should().Be("17");
}

public class Custom_SVO
{
    [Test]
    public void uses_the_behavior()
        => GlobalSvo.Parse("qowaiv").ToString().Should().Be("QOWAIV");
}
