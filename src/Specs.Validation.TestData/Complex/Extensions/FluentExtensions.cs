using FluentValidation;
using Qowaiv;
using Qowaiv.Financial;
using System.Collections;
using System.Globalization;

namespace Qowaiv.Validation.TestData.Complex;

internal static class FluentExtensions
{
    private static readonly Date MinHdnDatum = new(1000, 01, 01);
    private static readonly Date MaxHdnDatum = new(3000, 01, 01);

    extension<Tmodel>(IRuleBuilder<Tmodel, Amount> builder)
    {
        public IRuleBuilderOptions<Tmodel, Amount> MultipleOf(decimal factor)
            => builder.Must((_, amount) => IsMultiple((decimal)amount, factor));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, Amount?> builder)
    {
        public IRuleBuilderOptions<Tmodel, Amount?> MultipleOf(decimal factor)
            => builder.Must((_, amount) => amount is null || IsMultiple((decimal)amount.GetValueOrDefault(), factor));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, Percentage> builder)
    {
        public IRuleBuilderOptions<Tmodel, Percentage> MultipleOf(Percentage factor)
            => builder.Must((_, percentage) => IsMultiple((decimal)percentage, (decimal)factor));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, Percentage?> builder)
    {
        public IRuleBuilderOptions<Tmodel, Percentage?> MultipleOf(Percentage factor)
            => builder.Must((_, percentage) => percentage is null || IsMultiple((decimal)percentage.GetValueOrDefault(), (decimal)factor));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, Date> builder)
    {
        public IRuleBuilderOptions<Tmodel, Date> HdnDatum()
            => builder.Must((_, date) => date >= MinHdnDatum && date < MaxHdnDatum);
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, Date?> builder)
    {
        public IRuleBuilderOptions<Tmodel, Date?> HdnDatum()
            => builder.Must((_, date) => date is null || (date.GetValueOrDefault() >= MinHdnDatum && date.GetValueOrDefault() < MaxHdnDatum));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, string?> builder)
    {
        public IRuleBuilderOptions<Tmodel, string?> HdnId()
            => builder.Must((_, value) => value is null || IsNCName(value));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, int> builder)
    {
        public IRuleBuilderOptions<Tmodel, int> HdnNumeriek(int digits, int decimals = 0)
            => builder.Must((_, value) => IsValidHdnNumeriek(value, digits, decimals));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, int?> builder)
    {
        public IRuleBuilderOptions<Tmodel, int?> HdnNumeriek(int digits, int decimals = 0)
            => builder.Must((_, value) => value is null || IsValidHdnNumeriek(value.Value, digits, decimals));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, long> builder)
    {
        public IRuleBuilderOptions<Tmodel, long> HdnNumeriek(int digits, int decimals = 0)
            => builder.Must((_, value) => IsValidHdnNumeriek(value, digits, decimals));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, long?> builder)
    {
        public IRuleBuilderOptions<Tmodel, long?> HdnNumeriek(int digits, int decimals = 0)
            => builder.Must((_, value) => value is null || IsValidHdnNumeriek(value.Value, digits, decimals));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, HouseNumber> builder)
    {
        public IRuleBuilderOptions<Tmodel, HouseNumber> HdnNumeriek(int digits, int decimals = 0)
            => builder.Must((_, value) => IsValidHdnNumeriek(value, digits, decimals));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, YearSpan> builder)
    {
        public IRuleBuilderOptions<Tmodel, YearSpan> HdnNumeriek(int digits, int decimals = 0)
            => builder.Must((_, value) => IsValidHdnNumeriek(value, digits, decimals));
    }

    extension<Tmodel>(IRuleBuilder<Tmodel, YearSpan?> builder)
    {
        public IRuleBuilderOptions<Tmodel, YearSpan?> HdnNumeriek(int digits, int decimals = 0)
            => builder.Must((_, value) => value is null || IsValidHdnNumeriek(value.GetValueOrDefault(), digits, decimals));
    }

    extension<TModel, TEnum>(IRuleBuilder<TModel, TEnum> builder)
        where TEnum : struct, Enum
    {
        public IRuleBuilderOptions<TModel, TEnum> DefinedOnly()
            => builder.Must((_, value) => Enum.IsDefined(typeof(TEnum), value));
    }

    extension<TModel, TEnum>(IRuleBuilder<TModel, TEnum?> builder)
        where TEnum : struct, Enum
    {
        public IRuleBuilderOptions<TModel, TEnum?> DefinedOnly()
            => builder.Must((_, value) => value is null || Enum.IsDefined(typeof(TEnum), value.GetValueOrDefault()));
    }

    public static IRuleBuilderOptions<TModel, TProperty> Any<TModel, TProperty>(this IRuleBuilder<TModel, TProperty> builder)
        where TProperty : IEnumerable?
        => builder.Must((_, value) => value is not null && HasAny(value));

    public static IRuleBuilderOptions<TModel, TProperty> CollectionAtMost<TModel, TProperty>(this IRuleBuilder<TModel, TProperty> builder, int maximum)
        where TProperty : IEnumerable?
        => builder.Must((_, value) => value is null || (value is IEnumerable enumerable && Count(enumerable) <= maximum));

    private static bool IsNCName(string name)
    {
        if (name.Length > 0)
        {
            try
            {
                _ = System.Xml.XmlConvert.VerifyNCName(name);
                return true;
            }
            catch (System.Xml.XmlException)
            {
                return false;
            }
        }
        return true;
    }

    private static bool IsMultiple(decimal value, decimal factor)
    {
        var scale = Scale(factor);
        return (scale is { } s && value.Scale <= s) || value % factor is 0;
    }

    private static int? Scale(decimal factor) => factor switch
    {
        1m => 0,
        0.1m => 1,
        0.01m => 2,
        0.001m => 3,
        0.0001m => 4,
        0.00001m => 5,
        0.000001m => 6,
        0.0000001m => 7,
        0.00000001m => 8,
        _ => null,
    };

    private static bool IsValidHdnNumeriek(IFormattable number, int digits, int decimals)
    {
        if (number.ToString(default, CultureInfo.InvariantCulture) is not { Length: > 0 } str) return true;

        var length = str.Length;
        var dot = str.IndexOf('.');

        if (dot is not -1)
        {
            if (length - dot - 1 > decimals) return false;
            length = dot;
        }

        if (str[0] is '-') length--;

        return length <= digits;
    }

    private static bool HasAny(IEnumerable value)
    {
        if (value is ICollection collection) return collection.Count > 0;
        var enumerator = value.GetEnumerator();
        try { return enumerator.MoveNext(); }
        finally { (enumerator as IDisposable)?.Dispose(); }
    }

    private static long Count(IEnumerable value)
    {
        if (value is ICollection collection) return collection.Count;
        long count = 0;
        var enumerator = value.GetEnumerator();
        try { while (enumerator.MoveNext()) count++; }
        finally { (enumerator as IDisposable)?.Dispose(); }
        return count;
    }
}
