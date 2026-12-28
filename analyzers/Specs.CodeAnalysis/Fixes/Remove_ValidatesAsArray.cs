namespace Fixes.Remove_ValidatesAsArray;

public class Fixes
{
    [Test]
    public void Code() => new UseValidatesAsArrayOnBeneficialMembers()
        .ForCS()
        .AddSource(@"Cases/UseValidatesAsArrayOnBeneficialMembers.ToFix.cs")
        .AddReference<Qowaiv.Validation.DataAnnotations.ValidatesAsArrayAttribute>()
        .AddReference<System.Collections.IEnumerable>()
        .ForCodeFix<RemoveValidatesAsArrayAttribute>()
        .AddSource(@"Cases/UseValidatesAsArrayOnBeneficialMembers.Fixed.cs")
        .Verify();
}
