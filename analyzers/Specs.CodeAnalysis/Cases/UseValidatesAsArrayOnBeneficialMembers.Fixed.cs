using Qowaiv.Validation.DataAnnotations;
using System.Collections.Generic;

class Model
{
    public int[] Array { get; init; } = [];

    public Child Struct { get; init; }

    public SealedClass Sealed { get; init; } = new();

    public string StringValue { get; init; } = string.Empty;
}

readonly struct Child { }

sealed class SealedClass { }
