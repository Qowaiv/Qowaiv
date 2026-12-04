# System.DateTime
The [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime) is the
type to use when representing date and time. Interaction with Qowaiv SVO's
is provided:

``` C#
var more = new DateTime(2017, 06, 11) + 3.Months();
var less = new DateTime(2017, 06, 11) - 3.Months();

var later = new DateTime(2017, 06, 11).Add(DateSpan.FromDays(3));
var earlier = new DateTime(2017, 06, 11).Add(-DateSpan.FromDays(3));
```

`Add(DateSpan)` is an extension method in the `Qowaiv.Extensions` namespace.
