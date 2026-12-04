# SQL Client Timestamp

Represents a value of SQL Server's [`rowversion`](https://learn.microsoft.com/sql/t-sql/data-types/rowversion-transact-sql)
data type (`timestamp` is its synonym): an 8-byte number, unique within a database,
that SQL Server sets on every insert and update of a row. It is typically used to
detect that a row has changed since it was read.

``` csharp
using Qowaiv.Sql;

var version = Timestamp.Parse("0x00000000499602D2");
version.ToString();                       // "0x00000000499602D2"
(long)version;                            // 1234567890
version == Timestamp.Parse("1234567890"); // true
```

## Parsing
`Parse` and `TryParse` accept `0x` followed by a hexadecimal number, or a decimal
number.

``` csharp
Timestamp.Parse("0x75bcd15");          // 0x00000000075BCD15
Timestamp.Parse("123456789");          // 0x00000000075BCD15
Timestamp.TryParse("not a timestamp"); // null
Timestamp.Parse("not a timestamp");    // throws a FormatException
```

## Formatting
Without a format, a timestamp is written as `0x` and 16 hexadecimal digits. A
format is applied to the number:

``` csharp
var version = Timestamp.Parse("0x00000000499602D2");
version.ToString();                                       // "0x00000000499602D2"
version.ToString("#,##0", CultureInfo.InvariantCulture); // "1,234,567,890"
```

## Conversions
``` csharp
Timestamp version = 1234567890UL;       // implicit, from ulong
var fromLong = (Timestamp)1234567890L;
var asLong = (long)version;
var asUlong = (ulong)version;
var bytes = version.ToByteArray();      // or (byte[])version
var fromBytes = (Timestamp)bytes;       // the array must have 8 bytes

Timestamp.MinValue;                     // 0x0000000000000000
Timestamp.MaxValue;                     // 0xFFFFFFFFFFFFFFFF
```

Timestamps can be compared and sorted, also with `<`, `<=`, `>` and `>=`.

## Reading and writing
SQL Server returns a `rowversion` as 8 bytes. Pass a timestamp back as its bytes
too: `SvoParameter.CreateForSql` would pass it as a `ulong`, which `SqlParameter`
rejects ("The parameter data type of UInt64 is invalid").

``` csharp
var version = (Timestamp)reader.GetFieldValue<byte[]>("RowVersion");

command.CommandText = "UPDATE Customer SET Name = @Name WHERE Id = @Id AND RowVersion = @RowVersion";
command.Parameters.Add(new SqlParameter("@RowVersion", (byte[])version));
```

### Byte order
`ToByteArray()` and `Create(byte[])` use `BitConverter`, so on a little-endian
machine (x86, x64, ARM64) the least significant byte comes first. SQL Server
returns a `rowversion` most significant byte first: `0x00000000000007D9` arrives
as the bytes `00 00 00 00 00 00 07 D9`, and cast to a `Timestamp` those bytes
read as `0xD907000000000000`. Cast back with `(byte[])`, they are the same bytes
again, so the example above finds the row. The number and its text differ from
what SQL Server shows, though, and timestamps read this way don't sort in SQL
Server's order.

## Serialization
- **JSON**: written as a string, `"0x000000006E3AB701"`. Read from such a
  string, from a decimal string (`"1849341697"`) or from a number
  (`1849341697`). On .NET 10 and later, System.Text.Json handles timestamps by
  itself; for earlier frameworks, use
  [Qowaiv.Text.Json.Serialization](../json/Qowaiv.Text.Json.Serialization.md).
- **XML**: written and read as the same string, `0x00000000499602D2`.
- **OpenAPI**: `type: string`, `format: timestamp`, with
  `0x00000000000007D9` as example.
- **Type converter**: from and to strings and numbers.
