#if !NET48
using Specs;

namespace Financial.IBAN_generation;

internal class Markdown_file
{
    private static readonly FileInfo Location = new("../../../../../docs/svo/InternationalBankAccountNumber.md");

    [Test]
    public void Exists() => Location.Exists.Should().BeTrue();

    [Explicit]
    [Test]
    public void Generate_BBAN()
    {
        var writer = new StringBuilder();

        for (var f = 'A'; f <= 'Z'; f++)
        {
            for (var s = 'A'; s <= 'Z'; s++)
            {
                writer.Append(' ', 8);
                if (Country.TryParse($"{f}{s}") is not { } country)
                {
                    writer.AppendLine("default,");
                }
                else if (Infos.FirstOrDefault(i => i.Country == country) is { } info)
                {
                    writer.AppendLine(info.BbanData());
                }
                else
                {
                    writer.AppendLine($"""gen("{country.IsoAlpha2Code}"),""");
                }
            }
        }

        Console.WriteLine(writer);

        Skip.Test("Copy output to code file.");
    }

    [Explicit]
    [Test]
    public void Generate_BBAN_Random()
    {
        var test4 = regex("[ac]{4}");
        var test3 = regex("[ac]{3}");
        var test2 = regex("[ac]{2}nn");


        var writer = new StringBuilder();

        foreach(var info in Infos.OrderBy(i => i.Country))
        {
            writer.Append($"new(Country.{info.Country}, \"{info.Country}");

            var pattern = info.LookupPattern[2..];

            if (info.WithCurrency)
                pattern = pattern[..^3] + "EUR";

            pattern = test4.Replace(pattern, "TEST", 1);

            if (!pattern.Contains("TEST"))
                pattern = test3.Replace(pattern, "TST", 1);
            if (!pattern.Contains("TST"))
                pattern = test2.Replace(pattern, "TT00", 1);

            if (info.CheckSum is null)
                writer.Append("kk").Append(pattern[2..]);
            else
                writer.Append(pattern[..^2]).Append("kk");

            writer.AppendLine("\"),");
        }

        Console.WriteLine(writer);

        Skip.Test("Copy output to code file.");
    }

    [Explicit]
    [Test]
    public void Generate_JS_RegEx_Pattern()
    {
        foreach (var info in Infos.OrderBy(i => i.Example))
        {
            Console.WriteLine(info.JsRegex());
        }
        Skip.Test("Copy output to code file.");
    }

    [Test]
    [MethodDataSource(nameof(Infos))]
    public void BBan_length_equals_length(IbanInfo info)
        => info.BbanLength.Should().Be(info.Length);

    [Test]
    [MethodDataSource(nameof(Infos))]
    public void Reserved_zeros_match(IbanInfo info)
    {
        var fields = Regex.Split(info.Fields, "[^0]").Where(s => s.Length > 0).ToArray();
        var bban = new Regex(string.Join(".*", fields.Select(f => $"\\[{f}\\]")));

        bban.IsMatch(info.Bban).Should().BeTrue(because: $"Zero's of {info.Bban} and {info.Fields} should match");
    }

    [Test]
    [MethodDataSource(nameof(Infos))]
    public void Example_is_valid(IbanInfo info)
        => InternationalBankAccountNumber.TryParse(info.Example)
        .Should().NotBeNull(because: $"{info.Example} should be valid for {info.Country}.")
        .And.Subject.ToString().Should().NotBeEmpty();

    [Test]
    public void Supported_countries_match_overview()
        => InternationalBankAccountNumber.Supported
            .Should().BeEquivalentTo(Infos.Select(i => i.Country));

    [Test]
    [Arguments("ALkk 2121 1007 nnnn nnnn nnnn nnnn", "AL with invalid weighted checksum.")]
    [Arguments("BEkk nnnn nnnn nnnn", "BE with invalid MOD97 checksum.")]
    [Arguments("CZkk nnnn nnnn nnnn nnnn nnnn", "CZ with invalid MOD11 10 checksum.")]
    [Arguments("EEkk 0nnn nnnn nnnn nnnn", "EE bankcode can not start with 0.")]
    [Arguments("EEkk nnnn nnnn nnnn nnnn", "EE with invalid checksum.")]
    [Arguments("FIkk 1234 5600 0007 89", "FI with invalid Luhn checksum.")]
    [Arguments("MUkk BOMM nnnn nnnn nnnn nnnn 000Z ZZ", "MU with a non-existing currency.")]
    [Arguments("NLkk aaaa nnnn nnnn n", "NL too short.")]
    [Arguments("NLkk aaaa nnnn nnnn nnn", "NL too long.")]
    [Arguments("SCkk BANK nnnn nnnn nnnn nnnn nnnn ZZZ", "SC with a non-existing currency.")]
    [Arguments("USkk cccc aann ", "A non IBAN country with length 12.")]
    [Arguments("USkk cccc cccc nnnn nnnn nnnn nnnn nnnn nn", "A non IBAN country with length 34.")]
    [Arguments("BAkk nnnn nnnn nnnn nnnn", "BA with non-fixed checksum.")]
    [Arguments("MEkk nnnn nnnn nnnn nnnn nn", "ME with non-fixed checksum.")]
    [Arguments("MKkk nnnn nnnn nnnn nnn", "MK with non-fixed checksum.")]
    [Arguments("MRkk nnnn nnnn nnnn nnnn nnnn nnn", "MR with non-fixed checksum.")]
    [Arguments("PLkk nnnn nnnn nnnn nnnn nnnn nnnn", "PL with invalid checksum.")]
    [Arguments("PTkk nnnn nnnn nnnn nnnn nnnn n", "PT with non-fixed checksum.")]
    [Arguments("RSkk nnnn nnnn nnnn nnnn nn", "RS with non-fixed checksum.")]
    [Arguments("SIkk nnnn nnnn nnnn nnn", "SI with non-fixed checksum.")]
    [Arguments("SKkk nnnn nnnn nnnn nnnn nnnn", "SK with invalid MOD11 10 checksum.")]
    [Arguments("TLkk nnnn nnnn nnnn nnnn nnn", "TL with non-fixed checksum.")]
    [Arguments("TNkk nnnn nnnn nnnn nnnn nnnn", "TN with non-fixed checksum.")]
    [Arguments("CIkkaannnnnnnnnnnnnnnnnnnnnn")]
    public void Generate_IBAN(string bban, string? because = null)
    {
        var rnd = Rnd.New(bban.GetHashCode());
        string? iban = Generate(bban, rnd);

        iban.Should().NotBeNull(because);

        Console.WriteLine(iban);
    }

    private static string? Generate(string bban, Random rnd)
    {
        var sb = new StringBuilder();
        foreach (var ch in bban)
        {
            var digit = rnd.Next(0, 10).ToString()[0];
            var letter = (char)('A' + rnd.Next(0, 26));
            switch (ch)
            {
                case ' ': break;
                case 'a': sb.Append(letter); break;
                case 'c': sb.Append(rnd.NextDouble() > 0.5 ? digit : letter); break;
                case 'n': sb.Append(digit); break;
                default: sb.Append(ch); break;
            }
        }

        var str = sb.ToString();

        var iban = Enumerable.Range(0, 100)
            .Select(kk => str.Replace("kk", kk.ToString("00")))
            .Select(Mod97)
            .First(i => i is { });

        return iban;
    }

    private static readonly IbanInfo[] Infos = Init();

    private static IbanInfo[] Init()
    {
        using var reader = Location.OpenText();

        var infos = new List<IbanInfo>();

        while (reader.ReadLine() is { } line)
        {
            if (IbanInfo.Parse(line) is { } info)
            {
                infos.Add(info);
            }
        }
        return [.. infos];
    }

    private static string? Mod97(string iban)
    {
        iban = iban.Replace(" ", "");

        var mod = 0;
        for (var i = 0; i < iban.Length; i++)
        {
            // Calculate the first 4 characters (country and checksum) last
            var ch = iban[(i + 4) % iban.Length];
            var index = Mod97(ch);
            mod *= index > 9 ? 100 : 10;
            mod += index;
            mod %= 97;
        }
        return mod == 1 ? string.Join(" ", Chunk(iban)) : null;
    }

    [Pure]
    private static int Mod97(char ch)
        => ch <= '9'
            ? ch - '0'
            : ch - 'A' + 10;

    private static IEnumerable<string> Chunk(string str)
    {
        for (var i = 0; i < str.Length; i += 4)
        {
            yield return str.Length - i > 4
                ? str.Substring(i, 4)
                : str[i..];
        }
    }
}

internal sealed record IbanInfo(Country Country, int Length, string Bban, int? CheckSum, string Fields, YesNo Official, string Example)
{
    public int BbanLength
    {
        get
        {
            var total = 4;
            foreach (var block in Bban.Split(','))
            {
                total += int.TryParse(block[..^1], out int length) && block[^1] != '}'
                    ? length
                    : block.Length - 2;
            }

            return total;
        }
    }

    public bool WithCurrency => Fields[^1] is 'm';

    public string BbanData()
    {
        var sb = new StringBuilder()
            .Append($@"new(""{LookupPattern[..2]}""")
            .Append(", [0,0,");

        var bban = string.Join(',', LookupPattern[2..].ToCharArray());
        
        for (var d = '0'; d <= '9'; d++)
            bban = bban.Replace($"{d}", $"_{d}");


        sb.Append($"{bban}]");

        if (WithCurrency)
            sb.Append(", true");

        sb.Append("), // ");
        sb.Append(' ', 86 - sb.Length);
        sb.Append($"{Country.IsoAlpha2Code}: {Bban}");
        return sb.ToString();
    }

    public string LookupPattern
    {
        get
        {
            var pattern = new StringBuilder(InternationalBankAccountNumber.MaxLength)
               .Append(Country.IsoAlpha2Code)
               .Append(CheckSum is { } checksum ? checksum.ToString("00") : "nn");

            foreach (var block in Bban.Split(','))
            {
                var type = block.Last();

                if (!int.TryParse(block[..^1], out int length) && type == ']')
                {
                    pattern.Append(block[1..^1]);
                }
                else
                {
                    pattern.Append(type, length);
                }
            }
            return pattern.ToString();
        }
    }

    internal string LocalizedPattern()
        => CheckSum is { } c
        ? $@"Bban(Country.{Country.IsoAlpha2Code}, ""{Bban}"", checksum: {c:00}),"
        : $@"Bban(Country.{Country.IsoAlpha2Code}, ""{Bban}""),";

    public string JsRegex()
    {
        var sb = new StringBuilder("['")
            .Append(Country.IsoAlpha2Code)
            .Append("', /^");

        var first = true;

        foreach (var part in Bban.Split(','))
        {
            // put in checksum and/or merge it with the first part.
            if (first)
            {
                first = false;
                if (CheckSum is { } c)
                {
                    sb.Append(c.ToString("00"));
                }
                // on a merge, we continue.
                else if (part[^1] == 'n')
                {
                    var n = int.Parse(part[..^1]) + 2;
                    sb.Append($"\\d{{{n}}}");
                    continue;
                }
                else
                {
                    sb.Append("\\d{2}");
                }
            }

            sb.Append(part[^1] switch
            {
                'n' => $"\\d{{{part[..^1]}}}",
                'a' => $"[A-Z]{{{part[..^1]}}}",
                'c' => $"[A-Z0-9]{{{part[..^1]}}}",
                _ => part[1..^1],
            });
        }

        return sb
            .Append("$/],")
            // We do not have to make a single instance that explicit.
            .Replace("{1}", string.Empty)
            .ToString();
    }

    public override string ToString() => Example is { Length: > 0 } ? Example : Country.IsoAlpha2Code;

    public static IbanInfo? Parse(string line)
    {
        var parts = line.Split('|');
        if (parts.Length < 9) return null;
        parts = parts[1..];
        try
        {
            int? checksum = parts[3].Trim() is { Length: > 0 } t ? int.Parse(t) : null;
            return new(
                Country: Country.Parse(parts[4].Trim()[..2]),
                Length: int.Parse(parts[1].Trim()),
                Bban: parts[2].Replace(" ", ""),
                CheckSum: checksum,
                Fields: parts[4].Trim(),
                Official: YesNo.Parse(parts[5]),
                Example: parts[6].Trim());
        }
        catch (Exception x)
        {
            Console.Error.WriteLine($"{x.Message}: {line}");
            return null;
        }
    }
}
#endif
