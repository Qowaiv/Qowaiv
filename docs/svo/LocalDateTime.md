# Local date time
Explicitly marked local date time. It allows a clear distinction between local
and UTC-based date times: a `LocalDateTime` is a `DateTime` whose `Kind` is always `Local`.

```csharp
var meeting = new LocalDateTime(2017, 06, 10, 15, 00);

meeting.Date;                         // 2017-06-10
meeting.Hour;                         // 15
meeting.DayOfWeek;                    // DayOfWeek.Saturday
meeting.ToString("yyyy-MM-dd HH:mm"); // 2017-06-10 15:00
((DateTime)meeting).Kind;             // DateTimeKind.Local
```

## From and to DateTime
A `DateTime` becomes a `LocalDateTime` without a conversion: the clock time stays the same, and only
the kind changes. A UTC time of 13:00 becomes a local time of 13:00.

```csharp
var utc = new DateTime(2017, 06, 10, 13, 00, 00, DateTimeKind.Utc);
LocalDateTime local = utc; // 2017-06-10 13:00
DateTime dateTime = local; // Kind: DateTimeKind.Local
```

A [date](Date.md) or a `DateOnly` casts to a local date time at midnight.

## Calculating

```csharp
meeting + TimeSpan.FromHours(2);                   // 2017-06-10 17:00
meeting + MonthSpan.FromMonths(1);                 // 2017-07-10 15:00
meeting.Add(new DateSpan(0, 1, 3));                // 2017-07-13 15:00
new LocalDateTime(2017, 06, 11, 09, 30) - meeting; // 18:30:00, a TimeSpan
meeting.IsIn(Month.June);                          // true
meeting.IsIn(2017.CE());                           // true
```

`++` and `--` add or take off a day.

## Parsing
`Parse` and `TryParse` read a date and time like `DateTime.TryParse` does, with the culture's
notation. A time with an offset or a `Z` is converted to the time zone of the machine.

```csharp
LocalDateTime.Parse("2017-06-10 15:00");                          // 2017-06-10 15:00
LocalDateTime.Parse("10-6-2017 15:00", new CultureInfo("nl-NL")); // 2017-06-10 15:00
LocalDateTime.Parse("2017-06-10T13:00:00Z");                      // 2017-06-10 15:00 in Amsterdam
```

In JSON, a local date time is a string: `"2017-06-10 15:00:00"`, with fractions of a second only when
there are any (`"2017-06-10 15:00:12.345"`).
