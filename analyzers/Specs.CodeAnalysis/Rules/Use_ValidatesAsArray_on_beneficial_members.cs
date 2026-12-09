namespace Rules.Use_ValidatesAsArray_on_beneficial_members;

public class Verify
{
    [Test]
    public void CSharp() => new UseValidatesAsArrayOnBeneficialMembers()
        .ForCS()
        .AddSource(@"Cases/UseValidatesAsArrayOnBeneficialMembers.cs")
        .AddReference<Qowaiv.Validation.DataAnnotations.ValidatesAsArrayAttribute>()
        .AddReference<System.Collections.IEnumerable>()
        .Verify();
}
