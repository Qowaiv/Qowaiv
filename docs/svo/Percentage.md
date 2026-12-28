# Percentage
Represents a percentage. It supports parsing from per mile and per ten thousand
too. The basic thought is that `Percentage.Parse("14%")` represents the same value
as `0.14m`.

```csharp
// Creation
var parsed = Percentage.Parse("3.14");        // Parse: 3.14%;
var withSign = Percentage.Parse("3.14%");     // Parse: 3.14%;
var fromPerMille = Percentage.Parse("31.4‰"); // Parse: 3.14%;
var extension = 3.14m.Percent(); // Extension on decimal: 3.14%;

// Explicit casting
var cast = (Percentage)0.500; // 50%

// Manipulation
var p = 13.2m.Percent();
p++; // 14.2%;
var total = 400;
total *= 50.Percent(); // Total = 200;
var value = 50.0;
value += 10.Percent(); // value 55;

var rounded = 17.56m.Percent().Round(1); // 17.6%;

var complement = 25.Percent().Complement(); // 75%

var max = Percentage.Max(1.4m.Percent(), 1.8m.Percent()); // 1.8%;
var min = Percentage.Min(1.7m.Percent(), 1.9m.Percent()); // 1.7%;

var perMille = 15.5m.Percent().ToString("PM"); // 155‰
var perTenThousand = 0.34m.Percent().ToString("PT"); // 34‱
```
