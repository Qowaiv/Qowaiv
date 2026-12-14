using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using IbanNet;
using IbanNet.Registry;
using System.IO;
using System.Text.Json;
using Iban = Qowaiv.Financial.InternationalBankAccountNumber;
using IbanObject = IbanNet.Iban;

namespace Bench;

public partial class IbanBenchmark
{
    public class IBAN_read_JSON : JsonReaderBenchmark
    {
        public IBAN_read_JSON()
            => JsonSerializer.Serialize(Stream1, Data.Iban.String, options: Default);

        [Benchmark(OperationsPerInvoke = Data.Iban.Iterations)]
        public string[]? String()
            => JsonSerializer.Deserialize<string[]>(Stream1, options: Default);

        [Benchmark(Baseline = true, OperationsPerInvoke = Data.Iban.Iterations)]
        public Iban[]? Qowaiv()
            => JsonSerializer.Deserialize<Iban[]>(Stream1, options: Default);

        [Benchmark(Description = "Iban.NET", OperationsPerInvoke = Data.Iban.Iterations)]
        public IbanObject[]? Iban_NET()
           => JsonSerializer.Deserialize<IbanObject[]>(Stream1, options: Default);
    }

    public class IBAN_write_JSON : JsonWriterBenchmark
    {
        [Benchmark(OperationsPerInvoke = Data.Iban.Iterations)]
        public Stream String()
        {
            JsonSerializer.Serialize(Writer1, Data.Iban.String, options: Default);
            return Stream1;
        }

        [Benchmark(Baseline = true, OperationsPerInvoke = Data.Iban.Iterations)]
        public Stream Qowaiv()
        {
            JsonSerializer.Serialize(Writer1, Data.Iban.Svo, options: Default);
            return Stream1;
        }

        [Benchmark(Description = "Iban.NET", OperationsPerInvoke = Data.Iban.Iterations)]
        public Stream Iban_NET()
        {
            JsonSerializer.Serialize(Writer1, Data.Iban.Iban_NET, options: Default);
            return Stream1;
        }
    }

    [GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
    [CategoriesColumn]
    public class IBAN_Parse : IbanBenchmark
    {
        public readonly string?[] Outputs = new string?[Data.Iban.Iterations];
        public readonly Iban[] Ibans = new Iban[Data.Iban.Iterations];
        public readonly IbanObject?[] IbanObjects = new IbanObject?[Data.Iban.Iterations];
        public readonly string?[] Strings = new string?[Data.Iban.Iterations];

        private static readonly IbanParser IbanParser = new(IbanRegistry.Default);

        [Benchmark(Description = "Qowaiv", Baseline = true, OperationsPerInvoke = Data.Iban.Iterations)]
        [BenchmarkCategory("machine readable")]
        public Iban[] Qowaiv_MachineReadable()
        {
            if (Ibans.Length < Data.Iban.String.Length) throw new NotSupportedException("Range check could not been removed");

            for (var i = 0; i < Data.Iban.String.Length; i++)
            {
                Iban.TryParse(Data.Iban.String[i], null, out var iban);
                Ibans[i] = iban;
            }
            return Ibans;
        }

        [Benchmark(Description = "Iban.NET", OperationsPerInvoke = Data.Iban.Iterations)]
        [BenchmarkCategory("machine readable")]
        public IbanObject?[] IbanNet_MachineReadable()
        {
            if (IbanObjects.Length < Data.Iban.String.Length) throw new NotSupportedException("Range check could not been removed");

            for (var i = 0; i < Data.Iban.String.Length; i++)
            {
                _ = IbanParser.TryParse(Data.Iban.String[i], out var iban);
                IbanObjects[i] = iban;
            }
            return IbanObjects;
        }

        [Benchmark(Description = "Regex", OperationsPerInvoke = Data.Iban.Iterations)]
        [BenchmarkCategory("machine readable")]
        public string?[] Regex_MachineReadable()
        {
            if (Strings.Length < Data.Iban.String.Length) throw new NotSupportedException("Range check could not been removed");

            for (var i = 0; i < Data.Iban.String.Length; i++)
            {
                Strings[i] = RegexBasedParser.Parse(Data.Iban.String[i]);
            }
            return Strings;
        }

        [Benchmark(Description = "Qowaiv", Baseline = true, OperationsPerInvoke = Data.Iban.Iterations)]
        [BenchmarkCategory("human readable")]
        public Iban[] Qowaiv_HumanReadable()
        {
            if (Ibans.Length < Data.Iban.HumanReadable.Length) throw new NotSupportedException("Range check could not been removed");

            for (var i = 0; i < Data.Iban.HumanReadable.Length; i++)
            {
                Iban.TryParse(Data.Iban.HumanReadable[i], null, out var iban);
                Ibans[i] = iban;
            }
            return Ibans;
        }

        [Benchmark(Description = "Iban.NET", OperationsPerInvoke = Data.Iban.Iterations)]
        [BenchmarkCategory("human readable")]
        public IbanObject?[] IbanNet_HumanReadable()
        {
            if (IbanObjects.Length < Data.Iban.HumanReadable.Length) throw new NotSupportedException("Range check could not been removed");

            for (var i = 0; i < Data.Iban.HumanReadable.Length; i++)
            {
                _ = IbanParser.TryParse(Data.Iban.HumanReadable[i], out var iban);
                IbanObjects[i] = iban;
            }
            return IbanObjects;
        }

        [Benchmark(Description = "Regex", OperationsPerInvoke = Data.Iban.Iterations)]
        [BenchmarkCategory("human readable")]
        public string?[] Regex_HumanReadable()
        {
            if (Strings.Length < Data.Iban.HumanReadable.Length) throw new NotSupportedException("Range check could not been removed");

            for (var i = 0; i < Data.Iban.HumanReadable.Length; i++)
            {
                Strings[i] = RegexBasedParser.Parse(Data.Iban.HumanReadable[i]);
            }
            return Strings;
        }
    }
}
