# Qowaiv

## Domain-driven design bottom up
Qowaiv is a (Single) Value Object library. It aims to model reusable, immutable,
(Single) Value Objects that can be used in a wide variety of modeling scenarios,
both inside and outside a Domain-driven context.

## Package
This package contains multiple Single Value Objects, including but not limited to:
- Date (comparable to DateOnly, but also available for older .NET versions)
- Percentage
- EmailAddress
- International Bank Account Number (IBAN)
- Generic ID
- Generic SVO

## Performance
`InternationalBankAccountNumber` uses a specialized parser, without regular
expressions, and parses IBANs 3–7× faster than IbanNet (IBAN.NET). See the
[benchmarks](https://qowaiv.org/benchmarks/) for the results and how to
reproduce them.

## Further reading
More info can be found at https://github.com/Qowaiv/Qowaiv.
