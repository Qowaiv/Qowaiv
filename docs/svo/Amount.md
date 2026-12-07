# Amount
Represents money without the notion of the actual currency: a `decimal` with the operations that
money needs. When the currency matters, use [Money](Money.md).

```csharp
var amount = 1234.5m.Amount(); // or (Amount)1234.5m

amount.ToString("N");                           // 1,234.50
amount.ToString("N", new CultureInfo("nl-NL")); // 1.234,50
amount.ToString("C", Currency.EUR);             // €1,234.50
```

## Parsing
`Parse` and `TryParse` read a number with the culture's separators. A currency symbol or code may
be part of it; it is left out.

```csharp
Amount.Parse("1,234.50");                           // 1234.50
Amount.Parse("1.234,50", new CultureInfo("nl-NL")); // 1234.50
Amount.Parse("$1,234.50");                          // 1234.50
Amount.Parse("EUR 12.50");                          // 12.50
```

In JSON, an amount is a number (`1234.5`); a string with a number is read too.

## Formatting
The formats are those of `decimal`, but with the culture's settings for currencies: its separators,
and its number of digits after the decimal separator. In Japanese, where the yen has none:

```csharp
amount.ToString("N", new CultureInfo("ja-JP")); // 1,235
1234.5m.ToString("N", new CultureInfo("ja-JP")); // 1,234.500
```

With a [currency](Currency.md) as format provider, `C` gives the currency's symbol.

## Rounding
`Round` rounds a value halfway to the nearest even number (banker's rounding), unless a
`DecimalRounding` says otherwise. `RoundToMultiple` rounds to a multiple, such as 0.05 for cash.

```csharp
2.5m.Amount().Round();                                     // 2
3.5m.Amount().Round();                                     // 4
2.5m.Amount().Round(0, DecimalRounding.AwayFromZero);      // 3
12.43m.Amount().RoundToMultiple(0.05m);                    // 12.45
12.41m.Amount().RoundToMultiple(0.05m, DecimalRounding.Ceiling); // 12.45
```

## Calculating

```csharp
var price = 100m.Amount();

price * 21.Percent();  // 21.00: 21% of the price
price + 21.Percent();  // 121.00: the price plus 21%
price - 25.Percent();  // 75.00
price / 8m.Amount();   // 12.5: an amount divided by an amount is a decimal
(-12.5m).Amount().Abs(); // 12.5
Amount.Max(3m.Amount(), 7m.Amount(), 5m.Amount()); // 7
```
