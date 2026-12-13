namespace Clock_specs;

public class Default_behavior
{
    [Test]
    [SuppressMessage("Major Code Smell", "S6354:Use a testable date/time provider", Justification = "We test its working")]
    public void UtcNow_equals_DateTime_UtcNow()
        => Clock.UtcNow().Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMilliseconds(100));

    [Test]
    public void TimeZone_equals_TimeZoneInfo_Local()
        => Clock.TimeZone.Should().Be(TimeZoneInfo.Local);

    [Test]
    public void Now_equals_UTC_now_with_the_time_zone_offset()
    {
        using (Clock.SetTimeAndTimeZoneForCurrentContext(() => Svo.DateTime, TestTimeZones.EastAustraliaStandardTime))
        {
            Clock.Now().Should().Be(new DateTimeOffset(2017, 06, 11, 16, 15, 00, TimeSpan.FromHours(+10)));
        }
    }

    [Test]
    public void Now_for_time_zone_equals_UTC_now_with_the_time_zone_offset()
    {
        using (Clock.SetTimeAndTimeZoneForCurrentContext(() => Svo.DateTime, TestTimeZones.EastAustraliaStandardTime))
        {
            var now = Clock.Now(TestTimeZones.LeidenTime);
            now.Should().Be(new DateTimeOffset(2017, 06, 11, 06, 48, 00, TimeSpan.FromMinutes(+33)));
        }
    }
}public class Globally
{
    [Test]
    [NotInParallel]
    public void UtcNow_can_be_set()
    {
        Clock.SetTime(() => Svo.DateTime);
        Clock.UtcNow().Should().Be(Svo.DateTime);
    }

    [Test]
    [NotInParallel]
    public void TimeZone_can_be_set()
    {
        Clock.SetTimeZone(Svo.TimeZone);
        Clock.TimeZone.Should().Be(Svo.TimeZone);
    }

    [After(Test)]
    [SuppressMessage("Major Code Smell", "S6354:Use a testable date/time provider", Justification = "Tests the date/time provider")]
    public void TearDown()
    {
        Clock.SetTime(() => DateTime.UtcNow);
        Clock.SetTimeZone(TimeZoneInfo.Local);
    }
}

public class Date_time_kind
{
    [Test]
    [Arguments(DateTimeKind.Utc)]
    [Arguments(DateTimeKind.Local)]
    [Arguments(DateTimeKind.Unspecified)]
    public void UTC_for_UtcNow(DateTimeKind kind)
    {
        using (Clock.SetTimeForCurrentContext(() => new DateTime(2017, 06, 11, 06, 15, 00, kind)))
        {
            Clock.UtcNow().Kind.Should().Be(DateTimeKind.Utc);
        }
    }
}

public class For_current_execution_context_and_scope
{
    [Test]
    public void UtcNow_can_be_set()
    {
        using (Clock.SetTimeForCurrentContext(() => Svo.DateTime))
        {
            Clock.UtcNow().Should().Be(Svo.DateTime);
        }
        Clock.UtcNow().Should().NotBe(Svo.DateTime);
    }

#if NET10_0_OR_GREATER
    [Test]
    public void Can_Be_set_with_date_only()
    {
        using (Clock.SetTimeForCurrentContext(() => Svo.DateOnly))
        {
            Clock.UtcNow().Should().Be(Svo.Date);
        }
        Clock.UtcNow().Should().NotBe(Svo.Date);
    }
#endif

    [Test]
    public void TimeZone_can_be_set()
    {
        using (Clock.SetTimeZoneForCurrentContext(TestTimeZones.LeidenTime))
        {
            Clock.TimeZone.Should().Be(TestTimeZones.LeidenTime);
        }
    }

    [Test]
    public void UtcNow_and_TimeZone_can_be_set_together()
    {
        using (Clock.SetTimeAndTimeZoneForCurrentContext(() => Svo.DateTime, Svo.TimeZone))
        {
            Clock.UtcNow().Should().Be(Svo.DateTime);
            Clock.TimeZone.Should().Be(Svo.TimeZone);
        }
        Clock.UtcNow().Should().NotBe(Svo.DateTime);
        Clock.TimeZone.Should().NotBe(Svo.TimeZone);
    }

#if NET10_0_OR_GREATER
    [Test]
    public void UtcNow_and_TimeZone_with_DateOnly()
    {
        using (Clock.SetTimeAndTimeZoneForCurrentContext(() => Svo.DateOnly, Svo.TimeZone))
        {
            Clock.UtcNow().Should().Be(Svo.Date);
            Clock.TimeZone.Should().Be(Svo.TimeZone);
        }
        Clock.UtcNow().Should().NotBe(Svo.Date);
        Clock.TimeZone.Should().NotBe(Svo.TimeZone);
    }
#endif
}

public class Today
{
    [Test]
    public void UTC_based()
    {
        using (Clock.SetTimeAndTimeZoneForCurrentContext(() => Svo.DateTime, Svo.TimeZone))
        {
            Clock.UtcToday().Should().Be(new Date(2017, 06, 11));
        }
    }

    [Test]
    public void according_to_the_specified_time_zone()
    {
        using (Clock.SetTimeAndTimeZoneForCurrentContext(() => Svo.DateTime, Svo.TimeZone))
        {
            Clock.Today(TestTimeZones.AlaskanStandardTime).Should().Be(new Date(2017, 06, 10));
        }
    }

    [Test]
    public void according_to_the_current_time_zone_if_not_specified()
    {
        using (Clock.SetTimeAndTimeZoneForCurrentContext(() => Svo.DateTime, Svo.TimeZone))
        {
            Clock.Today().Should().Be(new Date(2017, 06, 11));
        }
    }
}
