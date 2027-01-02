using AwesomeAssertions.Extensions;

namespace Date_span_specs;

public class Is_comparable
{
    [Test]
    public void to_null_is_1() => Svo.DateSpan.CompareTo(Nil.Object).Should().Be(1);

    [Test]
    public void to_DateSpan_as_object()
    {
        object obj = Svo.DateSpan;
        Svo.DateSpan.CompareTo(obj).Should().Be(0);
    }

    [Test]
    public void to_DateSpan_only()
        => new object().Invoking(Svo.DateSpan.CompareTo).Should().Throw<ArgumentException>();

    [Test]
    public void can_be_sorted_using_compare()
    {
        var sorted = new[]
        {
            new DateSpan(0, 0, -1),
            DateSpan.Zero,
            DateSpan.Zero,
            new DateSpan(1, 2, 0),
            new DateSpan(0, 0, 500),
            new DateSpan(4, 0, -40),
        };

        var list = new List<DateSpan> { sorted[3], sorted[4], sorted[5], sorted[2], sorted[0], sorted[1] };
        list.Sort();

        list.Should().BeEquivalentTo(sorted);
    }

    [Test]
    public void by_operators_for_different_values()
    {
        DateSpan smaller = new(10, 3, -5);
        DateSpan bigger = new(10, 3, 2);

        (smaller < bigger).Should().BeTrue();
        (smaller <= bigger).Should().BeTrue();
        (smaller > bigger).Should().BeFalse();
        (smaller >= bigger).Should().BeFalse();
    }

    [Test]
    public void by_operators_for_equal_values()
    {
        DateSpan left = new(10, 3, -5);
        DateSpan right = new(10, 3, -5);

        (left < right).Should().BeFalse();
        (left <= right).Should().BeTrue();
        (left > right).Should().BeFalse();
        (left >= right).Should().BeTrue();
    }
}

public class Has_constant
{
    [Test]
    public void Zero_equals_default() => DateSpan.Zero.Should().Be(default);

    [Test]
    public void MaxValue_equals_DateMaxDateMin()
        => DateSpan.Subtract(Date.MaxValue, Date.MinValue).Should().Be(DateSpan.MaxValue);

    [Test]
    public void MinValue_equals_DateMinDateMax()
        => DateSpan.Subtract(Date.MinValue, Date.MaxValue).Should().Be(DateSpan.MinValue);
}

public class Has_properties
{
    [Test]
    [Arguments(1, 2, +3)]
    [Arguments(0, 0, +3)]
    [Arguments(9, 6, +0)]
    [Arguments(9, 6, -1)]
    [Arguments(-9, -6, -1)]
    public void days(int years, int months, int days)
        => new DateSpan(years, months, days).Days.Should().Be(days);

    [Test]
    [Arguments(1, 2, +3)]
    [Arguments(0, 0, +3)]
    [Arguments(9, 6, +0)]
    [Arguments(9, 6, -1)]
    [Arguments(-9, -6, -1)]
    public void months(int years, int months, int days)
        => new DateSpan(years, months, days).Months.Should().Be(months);

    [Test]
    [Arguments(1, 2, +3)]
    [Arguments(0, 0, +3)]
    [Arguments(9, 6, +0)]
    [Arguments(9, 6, -1)]
    [Arguments(-9, -6, -1)]
    public void years(int years, int months, int days)
        => new DateSpan(years, months, days).Years.Should().Be(years);

    [Test]
    [Arguments(014, 1, 2, +3)]
    [Arguments(012, 1, 0, +3)]
    [Arguments(117, 9, 9, +0)]
    [Arguments(006, 0, 6, -1)]
    [Arguments(-19, -1, -7, -1)]
    public void total_months(int total, int years, int months, int days)
        => new DateSpan(years, months, days).TotalMonths.Should().Be(total);
}

public class Can_be_parsed
{
    [Test]
    public void from_date_span_string()
        => DateSpan.Parse("5Y+3M+2D", CultureInfo.InvariantCulture).Should().Be(new DateSpan(5, 3, 2));

    [Test]
    [Arguments("en-GB", "10Y+3M-5D")]
    [Arguments("es-EC", "10Y+3M-5D")]
    public void from_string_with_different_formatting_and_cultures(CultureInfo culture, string input)
    {
        using (culture.Scoped())
        {
            DateSpan.Parse(input).Should().Be(Svo.DateSpan);
        }
    }

    [Test]
    public void from_valid_input_only_otherwise_throws_on_Parse()
    {
        using (TestCultures.en_GB.Scoped())
        {
            "invalid input".Invoking(DateSpan.Parse)
                .Should().Throw<FormatException>()
                .WithMessage("Not a valid date span");
        }
    }

    [Test]
    public void from_valid_input_only_otherwise_return_false_on_TryParse()
        => DateSpan.TryParse("invalid input", out _).Should().BeFalse();

    [Test]
    public void from_invalid_as_null_with_TryParse()
        => DateSpan.TryParse("invalid input").Should().BeNull();

    [Test]
    public void with_TryParse_returns_SVO()
    {
        using (TestCultures.en_GB.Scoped())
        {
            DateSpan.TryParse(Svo.DateSpan.ToString()).Should().Be(Svo.DateSpan);
        }
    }
}

public class Has_custom_formatting
{
    [Test]
    public void _default()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Svo.DateSpan.ToString().Should().Be("10Y+3M-5D");
        }
    }

    [Test]
    public void with_null_format_equal_to_default()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Svo.DateSpan.ToString(default(string)).Should().Be(Svo.DateSpan.ToString());
        }
    }

    [Test]
    public void with_string_empty_pattern_equal_to_default()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Svo.DateSpan.ToString(string.Empty).Should().Be(Svo.DateSpan.ToString());
        }
    }

    [Test]
    public void default_value_is_represented_as_0Y0M0D()
    {
        using (TestCultures.en_GB.Scoped())
        {
            default(DateSpan).ToString().Should().Be("0Y+0M+0D");
        }
    }

    [Test]
    public void with_empty_format_provider()
    {
        using (TestCultures.es_EC.Scoped())
        {
            Svo.DateSpan.ToString(FormatProvider.Empty).Should().Be("10Y+3M-5D");
        }
    }

    [Test]
    public void custom_format_provider_is_applied()
    {
        var formatted = Svo.DateSpan.ToString("Unit Test Format", FormatProvider.CustomFormatter);
        formatted.Should().Be("Unit Test Formatter, value: '10Y+3M-5D', format: 'Unit Test Format'");
    }

    [Test]
    [Arguments("0Y+0M+0D", 0, 0)]
    [Arguments("0Y+0M+1D", 0, 1)]
    [Arguments("0Y+1M+0D", 1, 0)]
    [Arguments("1Y+0M+0D", 12, 0)]
    [Arguments("1Y+0M+1D", 12, 1)]
    [Arguments("1Y+1M+1D", 13, 1)]
    [Arguments("0Y+0M-11D", 0, -11)]
    [Arguments("0Y+1M-12D", +1, -12)]
    [Arguments("0Y-1M-12D", -1, -12)]
    [Arguments("-1Y-1M+1D", -13, 1)]
    public void format_dependent(string formatted, int months, int days)
    {
        using (CultureInfoScope.NewInvariant())
        {
            new DateSpan(months, days).ToString().Should().Be(formatted);
        }
    }

    [Test]
    public void with_current_thread_culture_as_default()
    {
        using (new CultureInfoScope(culture: TestCultures.nl_NL, cultureUI: TestCultures.en_GB))
        {
            Svo.DateSpan.ToString(provider: null).Should().Be("10Y+3M-5D");
        }
    }
}

public class Is_valid
{
    [Test]
    [Arguments("23Y+0M+0D", "Without starting sign")]
    [Arguments("+9998Y+0M+0D", "A lot of years")]
    [Arguments("-9998Y+0M+0D", "A lot of years")]
    [Arguments("0Y+100000M+1D", "A lot of months")]
    [Arguments("0Y-100000M+1D", "A lot of months")]
    [Arguments("0Y+0M+3650000D", "A lot of days")]
    [Arguments("0Y+0M-3650000D", "A lot of days")]
    public void For(string str, string because)
        => DateSpan.TryParse(str).Should().NotBeNull(because);
}

public class Is_invalid
{
    [Test]
    public void for_empty_string() => DateSpan.TryParse(string.Empty).Should().BeNull();

    [Test]
    public void for_null() => DateSpan.TryParse(Nil.String).Should().BeNull();

    [Test]
    [Arguments("+9999Y+0M+0D", "Years out of reach")]
    [Arguments("-9999Y+0M+0D", "Years out of reach")]
    [Arguments("0Y+0M+4650000D", "Days out of reach")]
    [Arguments("0Y+0M-4650000D", "Days out of reach")]
    [Arguments("Not a date span", "Garbage")]
    public void For(string str, string because)
        => DateSpan.TryParse(str).Should().BeNull(because);
}

public class Is_equal_by_value
{
    [Test]
    public void not_equal_to_null()
        => Svo.DateSpan.Equals(null).Should().BeFalse();

    [Test]
    public void not_equal_to_other_type()
        => Svo.DateSpan.Equals(new object()).Should().BeFalse();

    [Test]
    public void not_equal_to_different_value()
        => Svo.DateSpan.Equals(DateSpan.Zero).Should().BeFalse();

    [Test]
    public void equal_to_same_value()
        => Svo.DateSpan.Equals(new DateSpan(10, 3, -5)).Should().BeTrue();

    [Test]
    public void equal_operator_returns_true_for_same_values()
        => (new DateSpan(10, 3, -5) == Svo.DateSpan).Should().BeTrue();

    [Test]
    public void equal_operator_returns_false_for_different_values()
        => (new DateSpan(10, 3, -5) == DateSpan.Zero).Should().BeFalse();

    [Test]
    public void not_equal_operator_returns_false_for_same_values()
        => (new DateSpan(10, 3, -5) != Svo.DateSpan).Should().BeFalse();

    [Test]
    public void not_equal_operator_returns_true_for_different_values()
        => (new DateSpan(10, 3, -5) != DateSpan.Zero).Should().BeTrue();

    [Test]
    public void formatted_and_unformatted_are_equal()
    {
        var l = DateSpan.Parse("3Y-0M+3D", CultureInfo.InvariantCulture);
        var r = DateSpan.Parse("-0y+36m+3d", CultureInfo.InvariantCulture);
        l.Equals(r).Should().BeTrue();
    }

    [Test]
    public void hash_code_is_value_based() => HashCodes
        .For(Svo.DateSpan, default).Should().BeConsistent();
}

public class Supports_type_conversion
{
    [Test]
    public void via_TypeConverter_registered_with_attribute()
        => typeof(DateSpan).Should().HaveTypeConverterDefined();

    [Test]
    public void from_string()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Converting.From("10Y+3M-5D").To<DateSpan>().Should().Be(Svo.DateSpan);
        }
    }

    [Test]
    public void to_string()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Converting.ToString().From(Svo.DateSpan).Should().Be("10Y+3M-5D");
        }
    }
}

public class Supports_JSON_serialization
{
#if NET10_0_OR_GREATER
    [Test]
    [Arguments(null, "0Y+0M+0D")]
    [Arguments(0L, "0Y+0M+0D")]
    [Arguments("0Y+0M+0D", "0Y+0M+0D")]
    [Arguments("1Y+8M+3D", "1Y+8M+3D")]
    public void System_Text_JSON_deserialization(object json, DateSpan svo)
        => JsonTester.Read_System_Text_JSON<DateSpan>(json).Should().Be(svo);

    [Test]
    [Arguments("1Y+8M+3D", "1Y+8M+3D")]
    public void System_Text_JSON_serialization(DateSpan svo, object json)
        => JsonTester.Write_System_Text_JSON(svo).Should().Be(json);
#endif
    [Test]
    [Arguments(0L, "0Y+0M+0D")]
    [Arguments("0Y+0M+0D", "0Y+0M+0D")]
    [Arguments("1Y+8M+3D", "1Y+8M+3D")]
    public void convention_based_deserialization(object json, DateSpan svo)
        => JsonTester.Read<DateSpan>(json).Should().Be(svo);

    [Test]
    [Arguments("1Y+8M+3D", "1Y+8M+3D")]
    public void convention_based_serialization(DateSpan svo, object json)
        => JsonTester.Write(svo).Should().Be(json);

    [Test]
    [Arguments("Invalid input", typeof(FormatException))]
    [Arguments("2017-06-11", typeof(FormatException))]
    [Arguments(true, typeof(InvalidOperationException))]
    public void throws_for_invalid_json(object json, Type exceptionType)
        => json
            .Invoking(JsonTester.Read<DateSpan>)
            .Should().Throw<Exception>()
            .And.Should().BeOfType(exceptionType);
}

public class Is_Open_API_data_type
{
    [Test]
    public void with_info()
       => OpenApiDataType.FromType(typeof(DateSpan))
       .Should().Be(new OpenApiDataType(
           dataType: typeof(DateSpan),
           description: "Date span, specified in years, months and days.",
           example: "1Y+10M+16D",
           type: "string",
           format: "date-span",
           pattern: @"[+-]?[0-9]+Y[+-][0-9]+M[+-][0-9]+D"));
}

public class Supports_XML_serialization
{
    [Test]
    public void using_XmlSerializer_to_serialize()
    {
        var xml = Serialize.Xml(Svo.DateSpan);
        xml.Should().Be("10Y+3M-5D");
    }

    [Test]
    public void using_XmlSerializer_to_deserialize()
    {
        var svo = Deserialize.Xml<DateSpan>("10Y+3M-5D");
        svo.Should().Be(Svo.DateSpan);
    }

    [Test]
    public void using_DataContractSerializer()
    {
        var round_tripped = SerializeDeserialize.DataContract(Svo.DateSpan);
        Svo.DateSpan.Should().Be(round_tripped);
    }

    [Test]
    public void as_part_of_a_structure()
    {
        var structure = XmlStructure.New(Svo.DateSpan);
        var round_tripped = SerializeDeserialize.Xml(structure);
        structure.Should().Be(round_tripped);
    }

    [Test]
    public void has_no_custom_XML_schema()
    {
        IXmlSerializable obj = Svo.DateSpan;
        obj.GetSchema().Should().BeNull();
    }
}

public class Can_be_operated
{
    [Test]
    public void negate_negates_values()
    {
        var negated = -Svo.DateSpan;
        negated.Should().Be(new DateSpan(-10, -3, +5));
    }

    [Test]
    public void plus_does_nothing()
    {
        var plussed = +Svo.DateSpan;
        plussed.Should().Be(Svo.DateSpan);
    }
}

public class Can_be_added_to
{
    [Test]
    public void Date_times()
    {
        var date = 30.January(1999).At(13, 42).AsUtc();
        date.Add(DateSpan.FromMonths(1)).Should().Be(28.February(1999).At(13, 42).AsUtc());
    }

    [Test]
    public void Date_times_by_addition()
    {
        var added = Svo.DateTime + Svo.DateSpan;
        added.Should().Be(new DateTime(2027, 09, 06, 06, 15, 00, DateTimeKind.Local));
    }

    [Test]
    public void Date_times_by_subtraction()
    {
        var subtracted = Svo.DateTime - Svo.DateSpan;
        subtracted.Should().Be(new DateTime(2007, 03, 16, 06, 15, 00, DateTimeKind.Local));
    }

#if NET10_0_OR_GREATER
    [Test]
    public void Date_onlys_by_addition()
    {
        var added = Svo.DateOnly + Svo.DateSpan;
        added.Should().Be(new DateOnly(2027, 09, 06));
    }

    [Test]
    public void Date_onlys_by_subtraction()
    {
        var subtracted = Svo.DateOnly - Svo.DateSpan;
        subtracted.Should().Be(new DateOnly(2007, 03, 16));
    }
#endif
}

public class Can_create
{
    [Test]
    public void from_days()
        => DateSpan.FromDays(4).Should().Be(new DateSpan(0, 4));

    [Test]
    public void from_months()
        => DateSpan.FromMonths(17).Should().Be(new DateSpan(17, 0));

    [Test]
    public void from_years()
        => DateSpan.FromYears(17).Should().Be(new DateSpan(17, 0, 0));

    [Test]
    public void Age_form_Date_without_months()
    {
        using (Clock.SetTimeForCurrentContext(() => new Date(2019, 10, 10)))
        {
            var age = DateSpan.Age(new Date(2017, 06, 11));
            age.Should().Be(new DateSpan(years: 2, months: 0, days: 121));
        }
    }

    [Test]
    [Arguments(18, 0, "2008-06-15", "2026-06-15")]
    [Arguments(33, 365, "1990-06-15", "2024-06-14")]
    [Arguments(19, 0, "2004-02-29", "2023-02-28")]
    [Arguments(20, 0, "2004-02-29", "2024-02-29")]
    public void Age_for_reference_Date_in_leap_years(int years, int days, Date date, Date reference)
        => DateSpan.Age(date, reference).Should().Be(new DateSpan(years, 0, days));

#if NET10_0_OR_GREATER

    [Test]
    public void Age_form_DateOnly_without_months()
    {
        using (Clock.SetTimeForCurrentContext(() => new Date(2019, 10, 10)))
        {
            var age = DateSpan.Age(new DateOnly(2017, 06, 11));
            age.Should().Be(new DateSpan(years: 2, months: 0, days: 121));
        }
    }

    [Test]
    [Arguments(18, 0, "2008-06-15", "2026-06-15")]
    [Arguments(33, 365, "1990-06-15", "2024-06-14")]
    [Arguments(19, 0, "2004-02-29", "2023-02-28")]
    [Arguments(20, 0, "2004-02-29", "2024-02-29")]
    public void Age_for_reference_DateOnly_in_leap_years(int years, int days, DateOnly date, DateOnly reference)
        => DateSpan.Age(date, reference).Should().Be(new DateSpan(years, 0, days));

    [Test]
    public void Age_for_reference_Date()
    {
        var age = DateSpan.Age(new DateOnly(2017, 06, 11), new DateOnly(2023, 11, 17));
        age.Should().Be(new DateSpan(years: 6, months: 0, days: 159));
    }

#endif
}

public class Can_add
{
    [Test]
    public void two_DateSpans()
    {
        var l = new DateSpan(12, 3, 4);
        var r = new DateSpan(-2, 2, 7);
        (l + r).Should().Be(new DateSpan(10, 5, 11));
    }

    [Test]
    public void days_to_DateSpan()
    {
        var span = new DateSpan(12, 3, 4);
        span.AddDays(17).Should().Be(new DateSpan(12, 3, 21));
    }

    [Test]
    public void months_to_DateSpan()
    {
        var span = new DateSpan(12, 3, 4);
        span.AddMonths(17).Should().Be(new DateSpan(12, 20, 4));
    }

    [Test]
    public void years_to_DateSpan()
    {
        var span = new DateSpan(12, 3, 4);
        span.AddYears(17).Should().Be(new DateSpan(29, 3, 4));
    }
}

public class Can_subtract
{
    [Test]
    public void two_DateSpans()
    {
        var l = new DateSpan(12, 3, 4);
        var r = new DateSpan(-2, 2, 7);
        (l - r).Should().Be(new DateSpan(14, 1, -3));
    }

    [Test]
    public void two_Dates()
        => DateSpan.Subtract(new Date(2023, 11, 17), Svo.Date)
        .Should().Be(new DateSpan(years: 6, months: 5, days: 6));

    [Test]
    [Arguments(+0, +364, "2018-06-10", "2017-06-11", DateSpanSettings.DaysOnly)]
    [Arguments(+0, -364, "2017-06-11", "2018-06-10", DateSpanSettings.DaysOnly)]
    [Arguments(+11, +30, "2018-06-10", "2017-06-11", DateSpanSettings.Default)]
    [Arguments(+12, -01, "2018-06-10", "2017-06-11", DateSpanSettings.MixedSigns)]
    [Arguments(+15, +14, "2018-06-10", "2017-02-27", DateSpanSettings.Default)]
    [Arguments(+15, +11, "2018-06-10", "2017-02-27", DateSpanSettings.DaysFirst)]
    [Arguments(+24, +119, "2019-10-08", "2017-06-11", DateSpanSettings.WithoutMonths)]
    [Arguments(+36, +119, "2020-10-08", "2017-06-11", DateSpanSettings.WithoutMonths)]
    [Arguments(+12, +331, "2019-05-08", "2017-06-11", DateSpanSettings.WithoutMonths)]
    [Arguments(+24, +332, "2020-05-08", "2017-06-11", DateSpanSettings.WithoutMonths)]
    [Arguments(+36, +119, "2020-10-08", "2017-06-11", DateSpanSettings.WithoutMonths | DateSpanSettings.DaysFirst)]
    [Arguments(+24, +331, "2020-05-08", "2017-06-11", DateSpanSettings.WithoutMonths | DateSpanSettings.DaysFirst)]
    [Arguments(+1, +1, "2023-03-01", "2023-01-31", DateSpanSettings.Default)]
    [Arguments(-11, -30, "2017-06-11", "2018-06-10", DateSpanSettings.Default)]
    [Arguments(-12, +01, "2017-06-11", "2018-06-10", DateSpanSettings.MixedSigns)]
    public void two_Dates_based_on_settings(int months, int days, Date d1, Date d2, DateSpanSettings settings)
    {
        var expected = new DateSpan(0, months, days);
        DateSpan.Subtract(d1, d2, settings).Should().Be(expected);
    }

    [Test]
    public void Default_has_no_mixed_signs_and_round_trips()
    {
        var dates = new[]
        {
            new Date(2016, 02, 29), new Date(2017, 01, 31), new Date(2017, 02, 28),
            new Date(2019, 05, 08), new Date(2020, 02, 29), new Date(2020, 05, 08),
            new Date(2020, 10, 08), new Date(2023, 01, 31), new Date(2023, 03, 01),
            new Date(2024, 02, 29), new Date(2024, 06, 14), new Date(2024, 06, 15),
            new Date(2026, 06, 15),
        };

        foreach (var min in dates)
        {
            foreach (var max in dates.Where(d => d >= min))
            {
                foreach (var settings in new[] { DateSpanSettings.Default, DateSpanSettings.WithoutMonths })
                {
                    var span = DateSpan.Subtract(max, min, settings);
                    span.TotalMonths.Should().BeGreaterThanOrEqualTo(0);
                    span.Days.Should().BeGreaterThanOrEqualTo(0);
                    min.Add(span).Should().Be(max);
                }
            }
        }
    }

#if NET10_0_OR_GREATER
    [Test]
    public void two_DateOnlys()
        => DateSpan.Subtract(new DateOnly(2023, 11, 17), Svo.DateOnly)
        .Should().Be(new DateSpan(years: 6, months: 5, days: 6));

    [Test]
    [Arguments(+0, +364, "2018-06-10", "2017-06-11", DateSpanSettings.DaysOnly)]
    [Arguments(+0, -364, "2017-06-11", "2018-06-10", DateSpanSettings.DaysOnly)]
    [Arguments(+11, +30, "2018-06-10", "2017-06-11", DateSpanSettings.Default)]
    [Arguments(+12, -01, "2018-06-10", "2017-06-11", DateSpanSettings.MixedSigns)]
    [Arguments(+15, +14, "2018-06-10", "2017-02-27", DateSpanSettings.Default)]
    [Arguments(+15, +11, "2018-06-10", "2017-02-27", DateSpanSettings.DaysFirst)]
    [Arguments(+24, +119, "2019-10-08", "2017-06-11", DateSpanSettings.WithoutMonths)]
    [Arguments(+36, +119, "2020-10-08", "2017-06-11", DateSpanSettings.WithoutMonths)]
    [Arguments(+12, +331, "2019-05-08", "2017-06-11", DateSpanSettings.WithoutMonths)]
    [Arguments(+24, +332, "2020-05-08", "2017-06-11", DateSpanSettings.WithoutMonths)]
    [Arguments(+36, +119, "2020-10-08", "2017-06-11", DateSpanSettings.WithoutMonths | DateSpanSettings.DaysFirst)]
    [Arguments(+24, +331, "2020-05-08", "2017-06-11", DateSpanSettings.WithoutMonths | DateSpanSettings.DaysFirst)]
    [Arguments(+1, +1, "2023-03-01", "2023-01-31", DateSpanSettings.Default)]
    [Arguments(-11, -30, "2017-06-11", "2018-06-10", DateSpanSettings.Default)]
    [Arguments(-12, +01, "2017-06-11", "2018-06-10", DateSpanSettings.MixedSigns)]
    public void two_DateOnlys_based_on_settings(int months, int days, Date d1, Date d2, DateSpanSettings settings)
    {
        var expected = new DateSpan(0, months, days);
        DateSpan.Subtract((DateOnly)d1, (DateOnly)d2, settings).Should().Be(expected);
    }
#endif
}

public class Throws_when
{
    [Test]
    public void Mutatation_overflows()
        => 1.Invoking(DateSpan.MaxValue.AddDays)
            .Should().Throw<OverflowException>()
            .WithMessage("DateSpan overflowed because the resulting duration is too long.");

    [Test]
    public void Ctor_arguments_are_out_of_range()
        => int.MaxValue.Invoking(n => new DateSpan(n, n))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("The specified years, months and days results in an un-representable DateSpan.");
}

public class Can_be_deconstructed
{
    [Test]
    public void in_years_months_and_days_part()
    {
        var (years, months, days) = Svo.DateSpan;
        years.Should().Be(10);
        months.Should().Be(3);
        days.Should().Be(-5);
    }
}
