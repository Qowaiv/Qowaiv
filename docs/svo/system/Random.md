# System.Random
The [`Random`](https://learn.microsoft.com/dotnet/api/system.random) class
can be used to generate [_pseudo_-random](https://en.wikipedia.org/wiki/Pseudorandomness)
data. The generation of the following SVOs is supported:

## Sequence
`NextSequence()` turns any random selector into an unbounded, lazily evaluated
sequence:

```csharp
// Calls Next() an infinite number of times.
foreach (var value in rnd.NextSequence(r => r.Next()))
{
    // ...
}
```

Values are drawn while enumerating; the sequence never ends, and values may
repeat.

## [Fraction](../Fraction.md)
`NextFraction()` returns a random fraction.

```csharp
var fraction = rnd.NextFraction();
var bounded = rnd.NextFraction(minValue: 1.DividedBy(3), maxValue: 2.DividedBy(3), maxDenominator: 256);
```

## [International Bank Account Number](../InternationalBankAccountNumber.md)
```csharp
// Generates an IBAN for a random supported country.
var iban = rnd.NextInternationalBankAccountNumber();

// Generates an IBAN for the given country.
var dutchIban = rnd.NextInternationalBankAccountNumber(Country.NL);
```

## [Burgerservicenummer](../../locale/nl/Burgerservicenummer.md)
```csharp
var bsn = rnd.NextBurgerservicenummer();
```

## [Date(../Date.md)]
```csharp
var date = rnd.NextDate();
var inrange = rnd.NextDate(new(2017, 06, 11), new(2000, 02, 14));
```

## [DateOnly(https://learn.microsoft.com/dotnet/api/system.dateonly)]
```csharp
var date = rnd.NextDateOnly();
var inrange = rnd.NextDateOnly(new(2017, 06, 11), new(2000, 02, 14));
```

## [RSIN](../../locale/nl/RSIN.md)
```csharp
var rsin = rnd.NextRsin();
```

The generated Burgerservicenummer and RSIN values are nine-digit test numbers
that satisfy the elfproef. They start with `999`, so they can be used as test
data without representing a real person or organisation.
