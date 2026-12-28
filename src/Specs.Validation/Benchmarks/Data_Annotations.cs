using Qowaiv.Validation.DataAnnotations;
using Specs.Validation.TestData;
using Specs.Validation.TestData.Small;

namespace Specs.Benchmarks.Data_Annotations;

public class Validate_is_valid_for
{
    private readonly SmallModel Model = Data.Small(1000);

    [Test]
    public void Qowaiv_AnnotatedModelValidator()
        => AnnotatedModelValidator.Validate(Model).Should().BeValid().WithoutMessages();

    [Test]
    public void FluentValidation_AbstractValidator()
        => new SmallModelValidator().Validate(Model).IsValid.Should().BeTrue();

    [Test]
    public void MiniValidator()
        => MiniValidation.MiniValidator.TryValidate(Model, out var _).Should().BeTrue();
}

public class Validate_is_valid_for_not_circular
{
    private readonly NotCircularModel Model = Data.NotCircular(1000);

    [Test]
    public void Qowaiv_AnnotatedModelValidator()
        => AnnotatedModelValidator.Validate(Model).Should().BeValid().WithoutMessages();

    [Test]
    public void FluentValidation_AbstractValidator()
        => new NotCircularModelValidator().Validate(Model).IsValid.Should().BeTrue();

    [Test]
    public void MiniValidator()
        => MiniValidation.MiniValidator.TryValidate(Model, out var _).Should().BeTrue();
}
