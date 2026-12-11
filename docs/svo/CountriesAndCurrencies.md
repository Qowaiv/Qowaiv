# Countries and currencies over time
A [country](Country.md) and a [currency](Currency.md) both have a start date, and an end date once
they no longer exist. Qowaiv also knows which currency a country used from which date. With that, it
gives the currency of a country on a date, and the countries that used a currency on a date.

## Countries
`StartDate` is the first day a country exists. `EndDate` is its last day, or `null` for a country that
still exists. `ExistsOnDate` includes both days.

```csharp
Country.CSXX.EnglishName;                          // "Serbia and Montenegro"
Country.CSXX.StartDate;                            // 2003-01-01
Country.CSXX.EndDate;                              // 2006-12-31
Country.CSXX.ExistsOnDate(new Date(2006, 12, 31)); // true
Country.CSXX.ExistsOnDate(new Date(2007, 01, 01)); // false
Country.RS.StartDate;                              // 2007-01-01
Country.NL.EndDate;                                // null: the country still exists
```

A country that existed when ISO 3166-1 was introduced, in 1974, starts on 1974-01-01: no country
starts earlier. Some start later, such as Czechia (`CZ`) on 1993-01-01, the day after Czechoslovakia
(`CSHH`) ended.

A country that no longer exists has the four-letter code of
[ISO 3166-3](https://en.wikipedia.org/wiki/ISO_3166-3) as its name: `CSXX` for Serbia and Montenegro,
`DDDE` for the German Democratic Republic. `IsoAlpha2Code` gives the two-letter code it had (`CS`,
`DD`).

`GetExisting(date)` gives the countries that exist on a date, and `GetExisting()` those of today.
`Country.All` has every country, including the ones that no longer exist.

```csharp
Country.GetExisting(new Date(1990, 10, 03)).Contains(Country.DDDE); // true
Country.GetExisting(new Date(1990, 10, 04)).Contains(Country.DDDE); // false
```

All countries and their dates are listed in [Countries](Countries.md).

## Currencies
A currency has the same members: `StartDate`, `EndDate` (`null` while it is in use), `ExistsOnDate`,
`GetExisting(date)` and `GetExisting()`. `Currency.AllCurrencies` has every currency, including the
ones no longer in use.

```csharp
Currency.NLG.EndDate;                              // 2001-12-31
Currency.NLG.ExistsOnDate(new Date(2001, 12, 31)); // true
Currency.NLG.ExistsOnDate(new Date(2002, 01, 01)); // false
Currency.EUR.StartDate;                            // 2002-01-01
Currency.DDM.StartDate;                            // 1948-06-21
Currency.USD.StartDate;                            // 0001-01-01
```

Most currencies have no start date in Qowaiv's data. Their `StartDate` is `Date.MinValue`
(0001-01-01), so they exist on every date up to their end date. All currencies and their dates are
listed in [Currency](Currency.md#all-currencies).

## The currency of a country
For each country, Qowaiv has a list of the currencies it used, each with the date it started using
it. The Netherlands, for example, used NLG and, from 2002-01-01, EUR. A currency without a date counts
from the country's first day. The list has no end dates: a currency stays in use until the country's
next currency starts, or until the country ends.

`GetCurrency(date)` gives:

- `Currency.Empty` if the country does not exist on that date;
- otherwise, of the country's currencies that started on or before that date, the one that started
  last. Of two that start on the same date, the one listed last wins;
- `Currency.Empty` if none of its currencies has started yet, or it has none.

```csharp
Country.NL.GetCurrency(new Date(2001, 12, 31));   // NLG
Country.NL.GetCurrency(new Date(2002, 01, 01));   // EUR
Country.DDDE.GetCurrency(new Date(1990, 06, 30)); // DDM
Country.DDDE.GetCurrency(new Date(1990, 07, 01)); // DEM
Country.DDDE.GetCurrency(new Date(1990, 10, 04)); // Currency.Empty: the country no longer exists
Country.CSHH.GetCurrency(new Date(1992, 12, 31)); // CSK
Country.CZ.GetCurrency(new Date(1992, 12, 31));   // Currency.Empty: the country does not exist yet
Country.CZ.GetCurrency(new Date(1993, 01, 01));   // CZK
Country.AQ.GetCurrency(new Date(2020, 01, 01));   // Currency.Empty: Antarctica has no currency in the list
```

Every country in the list has a currency from its first day. So the last case only happens for a
country that is not in the list: Antarctica (`AQ`), and former countries such as East Timor (`TPTL`)
and Sikkim (`SKIN`). `Country.Empty` and `Country.Unknown` give `Currency.Empty` too.

## The countries of a currency
`GetCountries(date)` works the other way round: it gives the countries that exist on that date, and
for which `GetCurrency(date)` gives this currency.

```csharp
Currency.EUR.GetCountries(new Date(2001, 12, 31)); // none
Currency.EUR.GetCountries(new Date(2002, 01, 01)); // AD, AT, AX, BE, BL, DE, ES, FI, FR, GF, GP, GR, IE, IT, LU, MC, MQ, NL, PM, PT, RE, SM, TF, VA, YT
Currency.NLG.GetCountries(new Date(2001, 12, 31)); // NL
Currency.NLG.GetCountries(new Date(2002, 01, 01)); // none: the Netherlands use EUR
Currency.DEM.GetCountries(new Date(1990, 07, 01)); // DE, DDDE
Currency.DEM.GetCountries(new Date(1990, 10, 04)); // DE: the German Democratic Republic no longer exists
```

`Currency.Empty.GetCountries(date)` gives the countries that exist on that date but have no currency,
such as `AQ`.

## The currency's own dates
`GetCurrency` and `GetCountries` look at the dates of the country and of the list, not at the
currency's own start and end date. Where these disagree, the list wins:

```csharp
Currency.SUR.EndDate;                              // 1990-12-31
Country.SUHH.EndDate;                              // 1991-12-31
Country.SUHH.GetCurrency(new Date(1991, 06, 01));  // SUR
Currency.SUR.GetCountries(new Date(1991, 06, 01)); // SUHH
Currency.SUR.ExistsOnDate(new Date(1991, 06, 01)); // false
```

To get only a currency that is in use on the date, check it:

```csharp
var currency = country.GetCurrency(date);
var inUse = currency.ExistsOnDate(date) ? currency : Currency.Empty;
```

## Today
`GetExisting()` without a date and `Currency.Current` use today's date from [Clock](../Clock.md).
`Currency.Current` is the currency of `Country.Current`, the current culture's country, on that date.
In a test, `Clock` can set the date:

```csharp
using (Clock.SetTimeForCurrentContext(() => new DateTime(2001, 12, 31)))
using (new CultureInfoScope("nl-NL"))
{
    Currency.Current;                              // NLG
    Currency.GetExisting().Contains(Currency.EUR); // false
    Country.GetExisting().Contains(Country.YUCS);  // true
}
```

Every method on this page that takes a `Date` also takes a `DateOnly` (not on .NET Standard 2.0).

## Where the data is

| Data                           | Source |
|:-------------------------------|:-------|
| Country start and end dates    | The Start date and End date columns of [Countries](Countries.md). A generator in the specs, [Countries_generation.cs](https://github.com/Qowaiv/Qowaiv/blob/main/specs/Qowaiv.Specs/Globalization/Countries_generation.cs), writes them to [CountryData.generated.cs](https://github.com/Qowaiv/Qowaiv/blob/main/src/Qowaiv/Generated/Globalization/CountryData.generated.cs). |
| Currency start and end dates   | The `_StartDate` and `_EndDate` keys in [CurrencyLabels.resx](https://github.com/Qowaiv/Qowaiv/blob/main/src/Qowaiv/Financial/CurrencyLabels.resx). |
| The currencies of each country | [CountryToCurrencyMappings.cs](https://github.com/Qowaiv/Qowaiv/blob/main/src/Qowaiv/Globalization/CountryToCurrencyMappings.cs). |
