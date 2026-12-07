using Qowaiv.Financial;

namespace Qowaiv.Json.UnitTests.Models;

internal class DtoClass
{
    public SvoWithFromJson Svo { get; set; }
    public int Identifier { get; set; }
    public decimal Decimal { get; set; }
    public Amount Amount { get; set; }
    public Percentage Percentage { get; set; }
    public string? Message { get; set; }
}
