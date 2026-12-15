using Qowaiv;
using Qowaiv.Validation.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace Qowaiv.Validation.TestData.Complex;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
[Validates(typeof(Date))]
public sealed class HdnDatumAttribute : ValidationAttribute
{
    private static readonly Date MinValue = new(1000, 01, 01);
    private static readonly Date MaxValue = new(3000, 01, 01);

    public override string ToString() => "[HdnDatum]";

    public override bool IsValid(object? value) => value switch
    {
        null => true,
        Date date => date >= MinValue && date < MaxValue,
        _ => throw UnsupportedType.ForAttribute<HdnDatumAttribute>(value.GetType()),
    };
}
