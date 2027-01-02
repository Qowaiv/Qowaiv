namespace Qowaiv.CodeGeneration.SingleValueObjects;

/// <summary>Parameters for the <see cref="IdGenerator"/>.</summary>
public sealed record IdParameters : BaseParameters
{
    /// <summary>The (full name) of the Id behavior.</summary>
    public required string Behavior { get; init; }

    /// <summary>The raw (underlying) type of the Id.</summary>
    public required string Raw { get; init; }
}
