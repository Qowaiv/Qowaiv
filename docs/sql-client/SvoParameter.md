# SQL Client SVO Parameter
To create a (SQL) parameter with an SVO as its value, use the `SvoParameter` factory
class. Its `CreateForSql` method returns a `SqlParameter` with a value SQL Server
can store.

``` csharp
using Qowaiv.Data;

using var command = new SqlCommand("SELECT Name FROM Customer WHERE Birthday = @Birthday", connection);
command.Parameters.Add(SvoParameter.CreateForSql("@Birthday", birthday));
```

## Values

| Value                                      | Parameter value                     |
|--------------------------------------------|-------------------------------------|
| `null`                                     | `DBNull.Value`                      |
| An empty SVO, such as `EmailAddress.Empty` | `DBNull.Value`                      |
| Any other SVO                              | The SVO cast to its underlying type |
| Anything else                              | The value itself                    |

``` csharp
SvoParameter.CreateForSql("@Birthday", new Date(2017, 06, 11));          // DateTime 2017-06-11
SvoParameter.CreateForSql("@Vat", 21.Percent());                          // 0.21m
SvoParameter.CreateForSql("@Sex", Sex.Female);                            // (byte)2
SvoParameter.CreateForSql("@Id", Uuid.NewUuid());                         // a Guid
SvoParameter.CreateForSql("@Iban", InternationalBankAccountNumber.Empty); // DBNull.Value
SvoParameter.CreateForSql("@Count", 17);                                  // 17
```

A `Percentage` is passed as a fraction: 21% as `0.21`. A `Money` is passed as its
amount only, without its currency.

## Supported types
The underlying type is the one the type's `[SingleValueObject]` attribute names,
and `CreateForSql` needs a public cast to it. Of Qowaiv's own types, `Amount`,
`CasRegistryNumber`, `Date`, `Elo`, `HouseNumber`, `LocalDateTime`, `Money`,
`MonthSpan`, `Percentage`, `Sex`, `StreamSize`, `Uuid` and `YearSpan` have one.

The other types have no such cast, and `CreateForSql` throws an
`InvalidCastException` for any of their values except the empty one. That includes
every type stored as a string, such as `EmailAddress`,
`InternationalBankAccountNumber`, `PostalCode` and `Country`, and also `Year`,
`Month`, `YearMonth` and `YesNo`. `Timestamp` has a cast to `ulong`, but
`SqlParameter` doesn't accept a `ulong`; see [Timestamp](Timestamp.md#reading-and-writing).

## Your own Single Value Objects
`CreateForSql` works for any type with the `[SingleValueObject]` attribute and a
public cast from the type to the underlying type the attribute names. If the
attribute includes `SingleValueStaticOptions.HasEmptyValue`, the type's `default`
is passed as `DBNull.Value`.

``` csharp
[SingleValueObject(SingleValueStaticOptions.HasEmptyValue, typeof(string))]
public readonly struct CustomerCode
{
    // ...
    public static explicit operator string(CustomerCode code) => code.ToString();
}
```
