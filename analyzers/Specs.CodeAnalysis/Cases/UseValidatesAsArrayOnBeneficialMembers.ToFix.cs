using Qowaiv.Validation.DataAnnotations;
using System.Collections.Generic;

class Model
{
    [ValidatesAsArray]
    public int[] Array { get; init; } = [];

    [ValidatesAsArray]
    public Child Struct { get; init; }

    [ValidatesAsArray]
    public SealedClass Sealed { get; init; } = new();

    [ValidatesAsArray]
    public string StringValue { get; init; } = string.Empty;
}

readonly struct Child { }

sealed class SealedClass { }
