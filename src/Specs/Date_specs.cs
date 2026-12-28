using AwesomeAssertions.Extensions;

namespace Date_specs;

public class Is_invalid
{
    [Test]
    public void for_empty_string() => Date.TryParse(string.Empty).Should().BeNull();
    [Test]
    public void for_null() => Date.TryParse(Nil.String).Should().BeNull();
}

public class Has_constant
{
    [Test]
    public void MinValue_represent_0001_01_01() => Date.MinValue.Should().Be(new Date(0001, 01, 01));

    [Test]
    public void MaxValue_represents_9999_12_13() => Date.MaxValue.Should().Be(new Date(9999, 12, 31));

    [Test]
    public void MinValue_equals_default() => Date.MinValue.Should().Be(default);
}

public class Is_equal_by_value
{
    [Test]
    public void not_equal_to_null()
        => Svo.Date.Equals(null).Should().BeFalse();

    [Test]
    public void not_equal_to_other_type()
        => Svo.Date.Equals(new object()).Should().BeFalse();

    [Test]
    public void not_equal_to_different_value()
        => Svo.Date.Equals(Date.MinValue).Should().BeFalse();

    [Test]
    public void equal_to_same_value()
        => Svo.Date.Equals(new Date(2017, 06, 11)).Should().BeTrue();

    [Test]
    public void equal_operator_returns_true_for_same_values()
        => (new Date(2017, 06, 11) == Svo.Date).Should().BeTrue();

    [Test]
    public void equal_operator_returns_false_for_different_values()
        => (new Date(2017, 06, 11) == Date.MinValue).Should().BeFalse();

    [Test]
    public void not_equal_operator_returns_false_for_same_values()
        => (new Date(2017, 06, 11) != Svo.Date).Should().BeFalse();

    [Test]
    public void not_equal_operator_returns_true_for_different_values()
        => (new Date(2017, 06, 11) != Date.MinValue).Should().BeTrue();

    [Test]
    public void formatted_and_unformatted_are_equal()
    {
        var l = Date.Parse("1970-02-14", CultureInfo.InvariantCulture);
        var r = Date.Parse("14 february 1970", CultureInfo.InvariantCulture);
        l.Equals(r).Should().BeTrue();
    }

    [Test]
    public void hash_code_is_value_based() => HashCodes
        .For(Svo.Date, default).Should().BeConsistent();

#if NET10_0_OR_GREATER
    [Test]
    public void equal_to_to_equivelant_date_only()
        => Svo.Date.Equals(Svo.DateOnly).Should().BeTrue();

    [Test]
    public void not_equal_to_to_different_date_only()
        => Svo.Date.Equals(Svo.DateOnly.AddDays(1)).Should().BeFalse();
#endif
}

public class Can_be_parsed
{
    [Test]
    public void from_ISO_8601_notation()
        => Date.Parse("1983-05-02", CultureInfo.InvariantCulture).Should().Be(new Date(1983, 05, 02));

    [Test]
    [Arguments("en-US", "06/11/2017")]
    [Arguments("en-GB", "11/06/2017")]
    [Arguments("nl-NL", "11-06-2017")]
    public void from_string_with_different_formatting_and_cultures(CultureInfo culture, string input)
    {
        using (culture.Scoped())
        {
            Date.Parse(input).Should().Be(Svo.Date);
        }
    }

    [Test]
    public void from_valid_input_only_otherwise_throws_on_Parse()
    {
        using (TestCultures.en_GB.Scoped())
        {
            "invalid input".Invoking(Date.Parse)
                .Should().Throw<FormatException>()
                .WithMessage("Not a valid date");
        }
    }

    [Test]
    public void from_valid_input_only_otherwise_return_false_on_TryParse()
        => Date.TryParse("invalid input", out _).Should().BeFalse();

    [Test]
    public void from_invalid_as_null_with_TryParse()
        => Date.TryParse("invalid input").Should().BeNull();

    [Test]
    public void with_TryParse_returns_SVO()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Date.TryParse(Svo.Date.ToString()).Should().Be(Svo.Date);
        }
    }
}

public class Can_be_created
{
    [Test]
    public void from_ticks()
    {
        var act = new Date(621393984000000017L);
        act.Should().Be(new Date(1970, 02, 14));
    }
}

public class Has_properties
{
    [Test]
    [Arguments(1970, 02, 14)]
    public void year_month_and_day(int year, int month, int day)
    {
        var date = new Date(year, month, day);
        date.Year.Should().Be(year);
        date.Month.Should().Be(month);
        date.Day.Should().Be(day);
    }

    [Test]
    public void day_of_week()
        => new Date(1970, 02, 14).DayOfWeek.Should().Be(DayOfWeek.Saturday);

    [Test]
    public void day_of_year()
        => new Date(1970, 02, 14).DayOfYear.Should().Be(45);

    [Test]
    [Arguments("0001-01-01", 0)]
    [Arguments("2017-06-11", 0_736_490)]
    [Arguments("9999-12-31", 3_652_058)]
    public void day_number(Date date, int dayNumber)
        => date.DayNumber.Should().Be(dayNumber);
}

public class Can_be_adjusted_with
{
    [Test]
    public void Date_span_with_months_first()
        => new Date(2017, 06, 11).Add(new DateSpan(2, 20)).Should().Be(new Date(2017, 08, 31));

    [Test]
    public void Date_span_with_days_first()
        => new Date(2017, 06, 11).Add(new DateSpan(2, 20), DateSpanSettings.DaysFirst).Should().Be(new Date(2017, 09, 01));

    [Test]
    public void Month_span()
        => new Date(2017, 06, 11).Add(3.Months()).Should().Be(new Date(2017, 09, 11));

    [Test]
    public void Year_span()
       => new Date(2017, 06, 11).Add(8.Years()).Should().Be(new Date(2025, 06, 11));

    [Test]
    public void adding_MonthSpan()
        => (Svo.Date + 3.Months()).Should().Be(new Date(2017, 09, 11));

    [Test]
    public void subtracting_MonthSpan()
        => (Svo.Date - 9.Months()).Should().Be(new Date(2016, 09, 11));

    [Test]
    public void adding_TimeSpan()
        => (Svo.Date + new TimeSpan(25, 30, 15)).Should().Be(new DateTime(2017, 06, 12, 01, 30, 15, DateTimeKind.Utc));

    [Test]
    public void subtracting_TimeSpan()
        => (Svo.Date - new TimeSpan(25, 30, 15)).Should().Be(new DateTime(2017, 06, 09, 22, 29, 45, DateTimeKind.Utc));

    [Test]
    public void increment()
    {
        var date = new Date(1970, 02, 14);
        date++;
        date.Should().Be(new Date(1970, 02, 15));
    }

    [Test]
    public void decrement()
    {
        var date = new Date(1970, 02, 14);
        date--;
        date.Should().Be(new Date(1970, 02, 13));
    }

    [Test]
    public void subtracting_two_dates_returns_TimeSpan()
        => (new Date(1970, 02, 14) - new Date(1970, 02, 12)).Should().Be(TimeSpan.FromDays(2));

    [Test]
    public void add_ticks()
        => new Date(1970, 02, 14).AddTicks(4000000000017L).Should().Be(new Date(1970, 02, 18));

    [Test]
    public void add_milliseconds()
        => new Date(1970, 02, 14).AddMilliseconds(3 * 24 * 60 * 60 * 1003).Should().Be(new Date(1970, 02, 17));

    [Test]
    public void add_seconds()
        => new Date(1970, 02, 14).AddSeconds(3 * 24 * 60 * 64).Should().Be(new Date(1970, 02, 17));

    [Test]
    public void add_minutes()
        => new Date(1970, 02, 14).AddMinutes(2 * 24 * 60).Should().Be(new Date(1970, 02, 16));

    [Test]
    public void add_hours()
        => new Date(1970, 02, 14).AddHours(41).Should().Be(new Date(1970, 02, 15));

    [Test]
    public void add_months()
        => new Date(1970, 02, 14).AddMonths(12).Should().Be(new Date(1971, 02, 14));

    [Test]
    public void add_years()
        => new Date(1970, 02, 14).AddYears(-12).Should().Be(new Date(1958, 02, 14));
}

public class Can_not_be_adjusted_with
{
    [Test]
    [Arguments(DateSpanSettings.WithoutMonths)]
    [Arguments(DateSpanSettings.DaysFirst | DateSpanSettings.MixedSigns)]
    public void Date_span_with(DateSpanSettings settings)
        => new Date(2017, 06, 11).Invoking(d => d.Add(new DateSpan(2, 20), settings))
        .Should().Throw<ArgumentOutOfRangeException>().WithMessage("Adding a date span only supports 'Default' and 'DaysFirst'.*");
}

public class Can_be_related_to
{
    [Test]
    public void matching_month()
        => new Date(2017, 06, 11).IsIn(Month.June).Should().BeTrue();

    [Test]
    public void non_matching_month()
       => new Date(2017, 06, 11).IsIn(Month.February).Should().BeFalse();

    [Test]
    public void matching_year()
        => new Date(2017, 06, 11).IsIn(2017.CE()).Should().BeTrue();

    [Test]
    public void non_matching_year()
       => new Date(2017, 06, 11).IsIn(2018.CE()).Should().BeFalse();
}

public class Can_not_be_related_to
{
    [Test]
    public void month_empty()
        => new Date(2017, 06, 11).IsIn(Month.Empty).Should().BeFalse();

    [Test]
    public void month_unknown()
       => new Date(2017, 06, 11).IsIn(Month.Unknown).Should().BeFalse();

    [Test]
    public void year_empty()
        => new Date(2017, 06, 11).IsIn(Year.Empty).Should().BeFalse();

    [Test]
    public void year_unknown()
       => new Date(2017, 06, 11).IsIn(Year.Unknown).Should().BeFalse();
}

public class Has_custom_formatting
{
    [Test]
    public void _default()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Svo.Date.ToString().Should().Be("11/06/2017");
        }
    }

    [Test]
    public void with_null_format_equal_to_default()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Svo.Date.ToString(default(string)).Should().Be(Svo.Date.ToString());
        }
    }

    [Test]
    public void with_string_empty_pattern_equal_to_default()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Svo.Date.ToString(string.Empty).Should().Be(Svo.Date.ToString());
        }
    }

    [Test]
    public void default_value_is_represented_as_0001_01_01()
    {
        using (TestCultures.en_GB.Scoped())
        {
            default(Date).ToString().Should().Be("01/01/0001");
        }
    }

    [Test]
    public void with_empty_format_provider()
    {
        using (TestCultures.es_EC.Scoped())
        {
            Svo.Date.ToString(FormatProvider.Empty).Should().Be("11/6/2017");
        }
    }

    [Test]
    public void custom_format_provider_is_applied()
    {
        var formatted = new Date(1970, 02, 14).ToString("d_M_yy", FormatProvider.CustomFormatter);
        formatted.Should().Be("Unit Test Formatter, value: '14_2_70', format: 'd_M_yy'");
    }

    [Test]
    [Arguments("en-GB", 1988, 8, 8, "yy-M-d", "88-8-8")]
    [Arguments("es-EC", 1988, 8, 8, "d", "8/8/1988")]
    [Arguments("nl-BE", 1970, 2, 14, "", "14/02/1970")]
    public void culture_dependent(CultureInfo culture, int year, int month, int day, string format, string formatted)
    {
        using (culture.Scoped())
        {
            new Date(year, month, day).ToString(format).Should().Be(formatted);
        }
    }

    [Test]
    public void with_current_thread_culture_as_default()
    {
        using (new CultureInfoScope(culture: TestCultures.nl_NL, cultureUI: TestCultures.en_GB))
        {
            Svo.Date.ToString(provider: null).Should().Be("11-06-2017");
        }
    }
}

public class Is_comparable
{
    [Test]
    public void to_null_is_1() => Svo.Date.CompareTo(Nil.Object).Should().Be(1);

    [Test]
    public void to_Date_as_object()
    {
        object obj = Svo.Date;
        Svo.Date.CompareTo(obj).Should().Be(0);
    }

    [Test]
    public void throws_on_compare_to_object_of_other_type()
        => new object().Invoking(Svo.Date.CompareTo).Should().Throw<ArgumentException>();

    [Test]
    public void can_be_sorted_using_compare()
    {
        var sorted = new[]
        {
            Date.MinValue,
            Date.MinValue,
            Date.Parse("1970-01-03"),
            Date.Parse("1970-02-01"),
            Date.Parse("1970-03-28"),
            Date.Parse("1970-04-12"),
        };

        var list = new List<Date> { sorted[3], sorted[4], sorted[5], sorted[2], sorted[0], sorted[1] };
        list.Sort();

        list.Should().BeEquivalentTo(sorted);
    }

    [Test]
    public void by_operators_for_different_values()
    {
        Date smaller = new(1990, 10, 17);
        Date bigger = new(1990, 10, 19);

        (smaller < bigger).Should().BeTrue();
        (smaller <= bigger).Should().BeTrue();
        (smaller > bigger).Should().BeFalse();
        (smaller >= bigger).Should().BeFalse();
    }

    [Test]
    public void by_operators_for_equal_values()
    {
        Date left = new(1990, 10, 17);
        Date right = new(1990, 10, 17);

        (left < right).Should().BeFalse();
        (left <= right).Should().BeTrue();
        (left > right).Should().BeFalse();
        (left >= right).Should().BeTrue();
    }
}

public class Supports_type_conversion
{
    [Test]
    public void via_TypeConverter_registered_with_attribute()
        => typeof(Date).Should().HaveTypeConverterDefined();

    [Test]
    public void from_null_string()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Converting.FromNull<string>().To<Date>().Should().Be(default);
        }
    }

    [Test]
    public void from_string()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Converting.From("2017-06-11").To<Date>().Should().Be(Svo.Date);
        }
    }

    [Test]
    public void from_DateTime()
        => Converting.From(new DateTime(2017, 06, 11, 00, 00, 000, DateTimeKind.Local)).To<Date>().Should().Be(Svo.Date);

#if NET10_0_OR_GREATER
    [Test]
    public void from_DateOnly()
        => Converting.From(Svo.DateOnly).To<Date>().Should().Be(Svo.Date);
#endif

    [Test]
    public void from_DateTimeOffset()
        => Converting.From(new DateTimeOffset(2017, 06, 11, 00, 00, 00, TimeSpan.Zero)).To<Date>().Should().Be(Svo.Date);

    [Test]
    public void from_LocalDateTime()
        => Converting.From(new LocalDateTime(2017, 06, 11)).To<Date>().Should().Be(Svo.Date);

    [Test]
    public void from_WeekDate()
        => Converting.From(new WeekDate(2017, 23, 7)).To<Date>().Should().Be(Svo.Date);

    [Test]
    public void from_year_month()
        => Converting.From(Svo.YearMonth).To<Date>().Should().Be(new Date(2017, 06, 01));

    [Test]
    public void to_string()
    {
        using (TestCultures.en_GB.Scoped())
        {
            Converting.ToString().From(Svo.Date).Should().Be("11/06/2017");
        }
    }

    [Test]
    public void to_DateTime()
        => Converting.To<DateTime>().From(Svo.Date).Should().Be(11.June(2017));

#if NET10_0_OR_GREATER
    [Test]
    public void to_DateOnly()
        => Converting.To<DateOnly>().From(Svo.Date).Should().Be(Svo.DateOnly);
#endif

    [Test]
    public void to_DateTimeOffset()
        => Converting.To<DateTimeOffset>().From(Svo.Date).Should().Be(new DateTimeOffset(2017, 06, 11, 00, 00, 00, TimeSpan.Zero));

    [Test]
    public void to_LocalDateTime()
        => Converting.To<LocalDateTime>().From(Svo.Date).Should().Be(new LocalDateTime(2017, 06, 11));

    [Test]
    public void to_WeekDate()
        => Converting.To<WeekDate>().From(Svo.Date).Should().Be(new WeekDate(2017, 23, 7));

    [Test]
    public void to_year_month()
        => Converting.To<YearMonth>().From(Svo.Date).Should().Be(Svo.YearMonth);
}

public class Supports_JSON_serialization
{
#if NET10_0_OR_GREATER
    [Test]
    [Arguments("2012-04-23", "2012-04-23")]
    [Arguments("2012-04-23T18:25:43.511Z", "2012-04-23")]
    [Arguments("2012-04-23T10:25:43-05:00", "2012-04-23")]
    public void System_Text_JSON_deserialization(object json, Date svo)
        => JsonTester.Read_System_Text_JSON<Date>(json).Should().Be(svo);

    [Test]
    [Arguments("2012-04-23", "2012-04-23")]
    public void System_Text_JSON_serialization(Date svo, object json)
        => JsonTester.Write_System_Text_JSON(svo).Should().Be(json);
#endif
    [Test]
    [Arguments("2012-04-23", "2012-04-23")]
    [Arguments("2012-04-23T18:25:43.511Z", "2012-04-23")]
    [Arguments("2012-04-23T10:25:43-05:00", "2012-04-23")]
    public void convention_based_deserialization(object json, Date svo)
      => JsonTester.Read<Date>(json).Should().Be(svo);

    [Test]
    [Arguments("2012-04-23", "2012-04-23")]
    public void convention_based_serialization(Date svo, object json)
        => JsonTester.Write(svo).Should().Be(json);

    [Test]
    [Arguments("Invalid input", typeof(FormatException))]
    [Arguments("yyyy-06-11", typeof(FormatException))]
    [Arguments(true, typeof(InvalidOperationException))]
    public void throws_for_invalid_json(object json, Type exceptionType)
        => json
            .Invoking(JsonTester.Read<Date>)
            .Should().Throw<Exception>()
            .And.Should().BeOfType(exceptionType);
}

public class Is_Open_API_data_type
{
    [Test]
    public void with_info()
       => OpenApiDataType.FromType(typeof(Date))
       .Should().Be(new OpenApiDataType(
           dataType: typeof(Date),
           description: "Full-date notation as defined by RFC 3339, section 5.6.",
example: "2017-06-10",
            type: "string",
            format: "date"));
}

public class Supports_XML_serialization
{
    [Test]
    public void using_XmlSerializer_to_serialize()
    {
        var xml = Serialize.Xml(Svo.Date);
        xml.Should().Be("2017-06-11");
    }

    [Test]
    public void using_XmlSerializer_to_deserialize()
    {
        var svo = Deserialize.Xml<Date>("2017-06-11");
        svo.Should().Be(Svo.Date);
    }

    [Test]
    public void using_DataContractSerializer()
    {
        var round_tripped = SerializeDeserialize.DataContract(Svo.Date);
        Svo.Date.Should().Be(round_tripped);
    }

    [Test]
    public void as_part_of_a_structure()
    {
        var structure = XmlStructure.New(Svo.Date);
        var round_tripped = SerializeDeserialize.Xml(structure);
        structure.Should().Be(round_tripped);
    }

    [Test]
    public void has_no_custom_XML_schema()
    {
        IXmlSerializable obj = Svo.Date;
        obj.GetSchema().Should().BeNull();
    }
}

#if NET10_0_OR_GREATER
public class Casts
{
    [Test]
    public void explicitly_from_DateOnly()
    {
        var casted = (Date)Svo.DateOnly;
        casted.Should().Be(Svo.Date);
    }

    [Test]
    public void implicitly_to_DateOnly()
    {
        DateOnly casted = Svo.Date;
        casted.Should().Be(Svo.DateOnly);
    }

    [Test]
    public void explicitly_from_DateTime()
    {
        var casted = (Date)new DateTime(2017, 06, 11, 00, 00, 00, DateTimeKind.Local);
        casted.Should().Be(Svo.Date);
    }

    [Test]
    public void implicitly_to_DateTime()
    {
        DateTime casted = Svo.Date;
        casted.Should().Be(new DateTime(2017, 06, 11, 00, 00, 00, DateTimeKind.Local));
    }

    [Test]
    public void implicitly_from_WeekDate()
    {
        Date casted = Svo.WeekDate;
        casted.Should().Be(Svo.Date);
    }

    [Test]
    public void implicitly_to_WeekDate()
    {
        WeekDate casted = Svo.Date;
        casted.Should().Be(Svo.WeekDate);
    }
}
#endif

public class Can_be_deconstructed
{
    [Test]
    public void in_year_month_and_day_part()
    {
        var (year, month, day) = Svo.Date;
        year.Should().Be(2017);
        month.Should().Be(6);
        day.Should().Be(11);
    }
}
