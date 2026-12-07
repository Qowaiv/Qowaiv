# Country
Represents a country based on an ISO 3166-1 code (or 3166-3 if the country no longer exists).

```csharp
var country = Country.Parse("NL");

country.IsoAlpha2Code;  // "NL"
country.IsoAlpha3Code;  // "NLD"
country.IsoNumericCode; // 528
country.EnglishName;    // "Netherlands"
country.CallingCode;    // "+31"
country.IsIndependent;  // true
country.StartDate;      // 1974-01-01
country.EndDate;        // null: the country still exists
```

All countries, with their codes, dates and names in every supported language, are listed in
[Countries](Countries.md).

## Parsing
`Parse` and `TryParse` accept the two-letter, the three-letter and the numeric code, and the English
name, in any casing. With a culture, they also accept the name in that culture's language. A country
that no longer exists is parsed from its four-letter code.

```csharp
Country.Parse("nld");         // NL
Country.Parse("528");         // NL
Country.Parse("netherlands"); // NL
Country.Parse("Duitsland", new CultureInfo("nl-NL")); // DE
Country.Parse("CSXX");        // Serbia and Montenegro
Country.Parse("?");           // Country.Unknown
```

In JSON, a country is its code (`"NL"`, or `"CSXX"` for a country that no longer exists); a number
is read as the numeric code (`528`).

## Formatting

| Format        | Gives                                                              | NL            |
|:--------------|:-------------------------------------------------------------------|:--------------|
| `n` (default) | the code: two letters, or four for a country that no longer exists | `NL`          |
| `2`           | the two-letter code                                                | `NL`          |
| `3`           | the three-letter code                                              | `NLD`         |
| `0`           | the numeric code, in three digits                                  | `528`         |
| `e`           | the English name                                                   | `Netherlands` |
| `f`           | the name in the culture's language                                 | `Netherlands` |

```csharp
Country.NL.ToString("f", new CultureInfo("nl-NL")); // Nederland
Country.BE.ToString("0");                           // 056
```

## Past and present
Besides the countries of today, Qowaiv knows the countries that no longer exist, and since when each
country exists.

```csharp
Country.CSXX.StartDate;                            // 2003-01-01
Country.CSXX.EndDate;                              // 2006-12-31
Country.CSXX.ExistsOnDate(new Date(2005, 01, 01)); // true
Country.RS.StartDate;                              // 2007-01-01
Country.GetExisting();                             // the countries that exist today
Country.All;                                       // all of them
```

A country's [currency](Currency.md) depends on the date too:

```csharp
Country.NL.GetCurrency(new Date(2001, 12, 31)); // NLG
Country.NL.GetCurrency(new Date(2002, 01, 01)); // EUR
```

How the dates of countries and currencies work together is explained in
[Countries and currencies over time](CountriesAndCurrencies.md).

## Cultures and regions

```csharp
Country.Create(new CultureInfo("nl-BE")); // BE
Country.Current;                          // the country of the current culture: BE for nl-BE

Country fromRegion = new RegionInfo("NL"); // NL
var region = (RegionInfo)Country.NL;
```

A neutral culture, such as `nl`, has no country: `Country.Create` then gives `Country.Empty`. Not
every country has a `RegionInfo` in .NET: for the German Democratic Republic (`Country.DDDE`),
`RegionInfoExists` is false, and the cast throws a `NotSupportedException`.

## Postal codes
`HasPostalCodeSystem()` tells whether a country uses postal codes: true for NL, false for AE (the
United Arab Emirates). A [postal code](PostalCode.md) is checked against the rules of its country.
