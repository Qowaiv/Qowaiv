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
