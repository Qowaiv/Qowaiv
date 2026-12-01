using Qowaiv.CodeAnalysis.Shared;

namespace Shared.Amount_specs;

public class Helper
{
    [Test]
    [Arguments("3")]
    [Arguments("42")]
    [Arguments("1_123")]
    [Arguments("1_123m")]
    [Arguments("1_123.12m")]
    [Arguments("1_123.123m")]
    [Arguments("1_123.1234m")]
    [Arguments("123")]
    [Arguments("12_123")]
    [Arguments("123_123")]
    [Arguments("000_123")]
    [Arguments("1_458.30m")]
    [Arguments("1_458.30M")]
    public void IsFormatted(string token) => Amount.IsFormatted(token).Should().BeTrue();

    [Test]
    [Arguments("2.740", "2.740m")]
    [Arguments("23.4D", "23.40m")]
    [Arguments(".23", "0.23m")]
    [Arguments(".23m", "0.23m")]
    [Arguments("1.234", "1.234m")]
    [Arguments("1_234.3m", "1_234.30m")]
    [Arguments("_458.3m", "458.30m")]
    [Arguments("23453_458.30m", "23_453_458.30m")]
    [Arguments("17E-2", "0.17m")]
    [Arguments("3.14e3", "3_140")]
    [Arguments("0b111", "7")]
    [Arguments("0xFF", "255")]
    public void Formats(string token, string format)
        => Amount.Format(token).Should().Be(format);
}
