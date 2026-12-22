namespace Globalization.Country_to_currency_specs;

internal class Get_Currency
{
    private static readonly Country[] WithoutCurrency = [Country.AQ];
    private static IEnumerable<Country> WithCurrency => Country.GetExisting().Except(WithoutCurrency);

    [Test]
    [MethodDataSource(nameof(WithCurrency))]
    public void Exists_on_start_Date(Country country)
        => country.GetCurrency(country.StartDate)
            .Should().NotBe(Currency.Empty, because: "{0} ({0:f}) on {1:yyyy-MM-dd}", country, country.StartDate);

    [Test]
    [MethodDataSource(nameof(WithCurrency))]
    public void Exist_on_end_Date(Country country)
    {
        var reference = country.EndDate ?? Clock.Today();
        country.GetCurrency(reference)
            .Should().NotBe(Currency.Empty, because: "{0} ({0:f}) on {1:yyyy-MM-dd}", country, reference);
    }

    [Test]
    public void based_on_Date()
        => Country.NL.GetCurrency(Svo.Date).Should().Be(Currency.EUR);

    [Test]
    public void empty_for_former_country_on_start_date()
        => Country.BF.GetCurrency(new Date(1980, 01, 01)).Should().Be(Currency.Empty);

    [Test]
    public void NLG_for_NL_on_the_last_day_of_its_validity()
        => Country.NL.GetCurrency(new Date(2001, 12, 31)).Should().Be(Currency.NLG);

    [Test]
    [Arguments("BY", "2016-06-30", "BYR")]
    [Arguments("BY", "2016-07-01", "BYN")]
    [Arguments("CSXX", "2003-07-02", "YUM")]
    [Arguments("CSXX", "2003-07-03", "CSD")]
    [Arguments("CW", "2025-03-30", "ANG")]
    [Arguments("CW", "2025-03-31", "XCG")]
    [Arguments("HR", "2022-12-31", "HRK")]
    [Arguments("HR", "2023-01-01", "EUR")]
    [Arguments("MR", "2017-12-31", "MRO")]
    [Arguments("MR", "2018-01-01", "MRU")]
    [Arguments("SL", "2022-06-30", "SLL")]
    [Arguments("SL", "2022-07-01", "SLE")]
    [Arguments("ST", "2017-12-31", "STD")]
    [Arguments("ST", "2018-01-01", "STN")]
    [Arguments("SX", "2025-03-30", "ANG")]
    [Arguments("SX", "2025-03-31", "XCG")]
    [Arguments("VE", "2018-08-19", "VEF")]
    [Arguments("VE", "2018-08-20", "VES")]
    [Arguments("YUCS", "1989-12-31", "YUD")]
    [Arguments("YUCS", "1990-01-01", "YUN")]
    [Arguments("YUCS", "1992-06-30", "YUN")]
    [Arguments("YUCS", "1992-07-01", "YUR")]
    [Arguments("YUCS", "1993-09-30", "YUR")]
    [Arguments("YUCS", "1993-10-01", "YOU")]
    [Arguments("YUCS", "1993-12-31", "YOU")]
    [Arguments("YUCS", "1994-01-01", "YUG")]
    [Arguments("YUCS", "1994-01-23", "YUG")]
    [Arguments("YUCS", "1994-01-24", "YUM")]
    [Arguments("ZW", "1980-04-17", "ZWC")]
    [Arguments("ZW", "1980-04-18", "ZWD")]
    [Arguments("ZW", "2006-07-31", "ZWD")]
    [Arguments("ZW", "2006-08-01", "ZWN")]
    [Arguments("ZW", "2008-07-31", "ZWN")]
    [Arguments("ZW", "2008-08-01", "ZWR")]
    [Arguments("ZW", "2009-02-02", "ZWR")]
    [Arguments("ZW", "2009-02-03", "ZWL")]
    [Arguments("ZW", "2009-04-11", "ZWL")]
    [Arguments("ZW", "2009-04-12", "USD")]
    [Arguments("ZW", "2019-02-24", "USD")]
    [Arguments("ZW", "2019-02-25", "ZWL")]
    [Arguments("ZW", "2024-04-07", "ZWL")]
    [Arguments("ZW", "2024-04-08", "ZWG")]
    public void changes_when_the_next_currency_starts(Country country, Date date, Currency currency)
        => country.GetCurrency(date).Should().Be(currency);

    [Test]
    [Arguments("BB", "BBD")]
    [Arguments("HT", "HTG")]
    [Arguments("MX", "MXN")]
    [Arguments("PA", "PAB")]
    public void own_currency_for(Country country, Currency currency)
        => country.GetCurrency(Svo.Date).Should().Be(currency);

#if NET10_0_OR_GREATER
    [Test]
    public void based_on_DateOnly()
        => Country.NL.GetCurrency(Svo.DateOnly).Should().Be(Currency.EUR);
#endif
}

internal class Get_Countries
{
    /// <remarks>
    /// Serbia and Montenegro (CSXX) has CSD until 2006-12-31, CSD itself ends on 2005-12-31.
    /// The USSR (SUHH) has SUR until 1991-12-31, SUR itself ends on 1990-12-31.
    /// </remarks>
    private static readonly Currency[] EndsBeforeCountry = [Currency.CSD, Currency.SUR];
    private static IEnumerable<Currency> WithStartDate => Currency.AllCurrencies.Where(c => c.StartDate > Date.MinValue);
    private static IEnumerable<Currency> WithEndDate => Currency.AllCurrencies.Where(c => c.EndDate.HasValue).Except(EndsBeforeCountry);

    [Test]
    [MethodDataSource(nameof(WithStartDate))]
    public void none_before_the_currency_starts(Currency currency)
        => currency.GetCountries(currency.StartDate.AddDays(-1)).Should().BeEmpty();

    [Test]
    [MethodDataSource(nameof(WithEndDate))]
    public void none_after_the_currency_ends(Currency currency)
        => currency.GetCountries(currency.EndDate!.Value.AddDays(+1)).Should().BeEmpty();
}
