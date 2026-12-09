using Qowaiv.Validation.DataAnnotations;
using System.Collections;
using System.Collections.Generic;

class Noncompliant
{
    [ValidatesAsArray] // Noncompliant {{Remove [ValidatesAsArray], it has no effect on this member}}
    public int[] Array { get; init; } = [];

    [ValidatesAsArray] // Noncompliant
    public Child Struct { get; init; }

    [ValidatesAsArray] // Noncompliant
    public SealedClass Sealed { get; init; } = new();

    [ValidatesAsArray] // Noncompliant
    public string StringValue { get; init; } = string.Empty;

    [ValidatesAsArray] // Noncompliant
    public int Number { get; init; }
}

class Compliant
{
    [ValidatesAsArray] // Compliant
    public List<Child> List { get; init; } = [];

    [ValidatesAsArray] // Compliant
    public IList<Child> IList { get; init; } = [];

    [ValidatesAsArray] // Compliant
    public ICollection<Child> Collection { get; init; } = [];

    [ValidatesAsArray] // Compliant
    public IEnumerable<Child> TypedEnumerable { get; init; } = [];

    [ValidatesAsArray] // Compliant
    public ISet<Child> Set { get; init; } = new HashSet<Child>();

    [ValidatesAsArray] // Compliant
    public NonSealedCollection NonSealed { get; init; } = new();

    [ValidatesAsArray] // Compliant
    public IEnumerable Untyped { get; init; } = System.Array.Empty<object>();

    [ValidatesAsArray] // Compliant
    public SealedNonGenericCollection SealedNonGeneric { get; init; } = new();
}

readonly struct Child { }

sealed class SealedClass { }

class NonSealedCollection : IEnumerable<Child>
{
    public IEnumerator<Child> GetEnumerator() => throw new System.NotImplementedException();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

sealed class SealedNonGenericCollection : IEnumerable
{
    public IEnumerator GetEnumerator() => throw new System.NotImplementedException();
}
