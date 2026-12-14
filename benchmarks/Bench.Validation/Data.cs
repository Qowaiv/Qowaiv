using MathNet.Numerics.Random;
using Qowaiv.Extensions;
using System.Collections.Immutable;
using System.Net;

namespace Benchmarks;

internal static class Data
{
    public static class Enums
    {
        public const int Iterations = 1_000_000;

        [Flags]
        public enum Bits
        {
            One = 1,
            Two = 2,
            Tre = 4,
            For = 8,
            Fiv = 16,
            Six = 32,
            Sev = 64,
            Eig = 128,
        };

        private static readonly HttpStatusCode[] codes = Enum.GetValues<HttpStatusCode>();

        public static readonly ImmutableArray<HttpStatusCode> Values = [.. Rnd.NextSequence(r => codes[r.Next(codes.Length)]).Take(1_000_000)];

        public static readonly ImmutableArray<Bits> Flags = [.. Rnd.NextSequence(r => (Bits)r.Next(256)).Take(1_000_000)];
    }

    public static readonly MersenneTwister Rnd = new(42);
}
