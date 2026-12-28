using Qowaiv.Validation.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Xml;

namespace Qowaiv.Validation.TestData.Complex;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
[Validates(typeof(string))]
public sealed class HdnIdAttribute() : ValidationAttribute(() => "Not a valid ID")
{
    public override bool IsValid(object? value) => value switch
    {
        null => true,
        string id => IsNCName(id),
        _ => throw UnsupportedType.ForAttribute<HdnIdAttribute>(value.GetType()),
    };

    private static bool IsNCName(string name)
    {
        if (name.Length > 0)
        {
            try
            {
                _ = XmlConvert.VerifyNCName(name);
                return true;
            }
            catch (XmlException)
            {
                // Catch exception indicating it is not a valid NCName.
                // MS does not expose this logic otherwise.
                return false;
            }
        }
        return true;
    }
}
