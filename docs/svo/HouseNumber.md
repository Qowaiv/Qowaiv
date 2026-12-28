# House number
Represents a house number in the range [1-999999999]. It holds only the number: an addition, such as
the "a" of 12a, is not part of it.

```csharp
HouseNumber number = 12;
var parsed = HouseNumber.Parse("12");

number.IsEven;                    // true
number.IsOdd;                     // false
HouseNumber.Parse("1024").Length; // 4: the number of digits
number.ToString("000");           // 012
(int)number;                      // 12
```

## Parsing
`Parse` and `TryParse` accept digits only: `12a`, `12 a`, `1,234`, `0` and `-3` are not house
numbers. `?` gives `HouseNumber.Unknown`, which is written as `?`, and an empty string gives
`HouseNumber.Empty`.

In JSON, a house number is written as a string (`"12"`); a number or a string is read.

## From a number
A number outside the range doesn't make a house number:

```csharp
HouseNumber.TryCreate(0);   // HouseNumber.Empty
HouseNumber.Create(0);      // throws an ArgumentOutOfRangeException
HouseNumber invalid = 0;    // throws an InvalidCastException
HouseNumber.TryCreate(null); // HouseNumber.Empty
```
