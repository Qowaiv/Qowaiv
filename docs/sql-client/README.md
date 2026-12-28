# Qowaiv Data SQL-client

[Qowaiv.Data.SqlClient](https://www.nuget.org/packages/Qowaiv.Data.SqlClient/)
adds two helpers for SQL Server, built on
[Microsoft.Data.SqlClient](https://www.nuget.org/packages/Microsoft.Data.SqlClient/):

- [`SvoParameter`](SvoParameter.md) creates a `SqlParameter` with a Single Value
  Object as its value.
- [`Timestamp`](Timestamp.md) is a Single Value Object for SQL Server's
  `rowversion` (`timestamp`) values.

``` bash
dotnet add package Qowaiv.Data.SqlClient
```
