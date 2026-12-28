using Qowaiv;
using Qowaiv.Humanizer;
using Qowaiv.Validation.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Qowaiv.Validation.TestData.Complex;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
[Validates(typeof(int))]
[Validates(typeof(long))]
[Validates(typeof(HouseNumber))]
public sealed class HdnNumeriekAttribute(int digits, int decimals)
    : ValidationAttribute(() => "Not a valid number")
{
    public HdnNumeriekAttribute() : this(0) { }

    public HdnNumeriekAttribute(int digits) : this(digits, 0) { }

    public int Digits { get; } = digits;

    public int Decimals { get; } = decimals;

    public override bool IsValid(object? value) => (value, Digits) switch
    {
        (null, _) => true,
        (int v, 2) => v is >= 0 and <= 99,
        (int v, 3) => v is >= 0 and <= 999,
        (int v, 6) => v is >= 0 and <= 999_999,
        (int v, 8) => v is >= 0 and <= 99_999_999,
        (int v, 9) => v is >= 0 and <= 999_999_999,
        (long v, 10) => v is >= 0 and <= 9_999_999_999,
        (long v, 15) => v is >= 0 and <= 999_999_999_999_999,
        (HouseNumber v, 5) => (int)v <= 99_999,
        (YearSpan v, 2) => v >= 0.Years() && v <= 99.Years(),
        (IFormattable formattable, _) => Digits == 0 || IsValid(formattable),
        _ => throw UnsupportedType.ForAttribute<HdnNumeriekAttribute>(value.GetType()),
    };

    private bool IsValid(IFormattable number)
    {
        if (number.ToString(default, CultureInfo.InvariantCulture) is not { Length: > 0 } str) return true;
        else
        {
            var length = str.Length;
            var dot = str.IndexOf('.');

            // Decimal part.
            if (dot is not -1)
            {
                if (length - dot - 1 > Decimals) return false;

                length = dot;
            }

            // Trim negative.
            if (str[0] is '-') length--;

            return length <= Digits;
        }
    }

    public override string FormatErrorMessage(string name)
    => string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, Digits, Decimals);
}
