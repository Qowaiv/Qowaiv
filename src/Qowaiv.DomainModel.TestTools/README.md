# Qowaiv.DomainModel.TestTools

## Package
This package contains helpers to make writing unit tests for Aggregates easier.

## Event buffer assertions
`HaveUncommittedEvents()` compares the uncommitted events of an aggregate's
event buffer in order: first by type, then by the values of their public
properties. `HaveCount()` checks the number of events in the buffer.

``` C#
var result = new FinancialEntry().AddLines(debit, credit);

result.Should().BeValid()
    .And.Value.Buffer.Should().HaveUncommittedEvents(
        new EntryLineAdded { GlAccount = "1300", Amount = 100 + Currency.EUR },
        new EntryLineAdded { GlAccount = "8000", Amount = -100 + Currency.EUR });
```

`Should()` on an event buffer is defined in both the `AwesomeAssertions` and the
`Qowaiv.DomainModel.TestTools` namespace. Import one of them: with both, the
call is ambiguous. `BeValid()` comes from Qowaiv.Validation.TestTools.

## Further reading
More info can be found at https://qowaiv.org/domain-model/#testing-aggregates.
