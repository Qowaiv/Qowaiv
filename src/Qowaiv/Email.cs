using System.Net;
using System.Net.Sockets;

namespace Qowaiv;

internal static partial class Email
{
    private const int NoMatch = -1;
    private const int PartLength = 64;
    private const int TotalLength = 254;
    private const char At = '@';
    private const char Dot = '.';
    private const char Dash = '-';
    private const char Quote = '"';

    [Pure]
    public static string? Parse(ReadOnlySpan<char> str)
    {
        // The char is first written than checked for its length, hence the
        // + 1 for the buffer.
        Span<char> buffer = stackalloc char[TotalLength + 1];
        return new Parser(str, buffer, 0).Email().Result;
    }

    private readonly ref struct Parser(ReadOnlySpan<char> input, Span<char> buffer, int length)
    {
        private readonly ReadOnlySpan<char> Input = input;
        private readonly Span<char> Buffer = buffer;
        private readonly int Length = length;

        private readonly bool Success => Length != NoMatch;

        private readonly bool Failure => Length == NoMatch || Input.Length < 2;

        public readonly string? Result
            => Success
                ? Buffer.ToString()
                : null;

        [Pure]
        [SuppressMessage("Style", "IDE0071", Justification = "FP: ref structs can not be interpolated directly.")]
        public override readonly string ToString()
          => Success
              ? $"Input = {Input.ToString()}, Result = {Buffer.ToString()}, Length = {Length}"
              : $"Input = {Input.ToString()}, Result = {Buffer.ToString()}, Success = false";

        [Pure]
        public readonly Parser Email()
            => DisplayName()
            .MailTo()
            .Local()
            .Domain();

        [Pure]
        private readonly Parser None() => new(Input, Buffer, NoMatch);

        /// <remarks>
        /// <![CDATA[
        /// Trims:
        /// * "[display]" [email]
        /// * [display] <[email]>
        /// * [email] ([display])
        ///
        /// if defined.
        /// ]]>
        /// </remarks>
        [Pure]
        private readonly Parser DisplayName()
        {
            var quote = QuoteLength();
            if (quote != NoMatch && char.IsWhiteSpace(Input[quote]))
            {
                return new(Input[quote..].TrimStart(), Buffer, Length);
            }
            else if (Input[^1] == '>')
            {
                var lt = Input.LastIndexOf('<');
                return lt != NoMatch
                    && Input.Length - lt > 4
                        ? new(Input[(lt + 1)..^1], Buffer, Length)
                        : None();
            }
            else if (Input[^1] == ')')
            {
                var op = Input.LastIndexOf('(');

                return op == NoMatch
                    || Input[(op + 1)..^1].Contains(')')
                        ? None()
                        : new(Input[..op].TrimEnd(), Buffer, Length);
            }
            else return this;
        }

        /// <remarks>Trims MailTo: prefix if used.</remarks>
        [Pure]
        private readonly Parser MailTo()
            => Input.StartsWith("MAILTO:", StringComparison.OrdinalIgnoreCase)
                ? new(Input[7..], Buffer, Length)
                : this;

        [Pure]
        private readonly Parser Local()
            => LocalRegular() is { Success: true } local
                ? local
                : LocalQuoted();

        [Pure]
        private readonly Parser LocalRegular()
        {
            if (Failure) return None();

            var (ch, index, len) = Next(-1, 0);
            char prev = default;

            while (index < Input.Length && len <= PartLength + 1)
            {
                // Not .. and not starting with a dot.
                if (ch.Is_EMAIL_Local
                    || (ch is Dot && prev is not Dot and not default(char)))
                {
                    prev = ch;
                    (ch, index, len) = Next(index, len);
                }
                else return ch is At && len > 1 && prev is not Dot
                    ? new(Input[++index..], Buffer, len)
                    : None();
            }
            return None();
        }

        [Pure]
        private readonly Parser LocalQuoted()
        {
            if (Failure) return None();

            var len = QuoteLength();

            return len.IsInRange(3, PartLength)
                && Next(len - 1, len) is { Ch: At } next
                    ? new(Input[(next.Index + 1)..], Buffer, next.Length)
                    : None();
        }

        [Pure]
        private readonly Parser Domain()
            => RegularDomain() is { Success: true } domain
                ? domain
                : IpDomain();

        [Pure]
        private readonly Parser RegularDomain()
        {
            if (Failure) return None();

            // Domain names are case-insensitive (RFC 1035, section 2.3.3), so
            // they are stored in lower case.
            var (ch, index, len) = Next(-1, Length, lower: true);
            char prev = default;
            var part = 0;

            while (part < PartLength && index < Input.Length)
            {
                part++;
                if (len > TotalLength) return None();
                else if (ch.Is_EMAIL_Domain) { /* Continue. */ }
                else if (ch is Dot)
                {
                    if (prev is Dot or Dash or default(char)) return None();
                    part = 0;
                }
                else if (ch is Dash)
                {
                    if (part is 1) return None();
                }
                else return None();

                prev = ch;
                (ch, index, len) = Next(index, len, lower: true);
            }
            var result = Buffer[..len];
            var last = result[^part..];
            return prev is not Dot and not Dash
                && part < PartLength
                && Is.FinalPart(last)
                    ? new(Input, result, len)
                    : None();
        }

        [Pure]
        private readonly Parser IpDomain() => IpBrackets().IpV4V6();

        [Pure]
        private readonly Parser IpBrackets()
            => !Failure && Input[0] is '[' && Input[^1] is ']'
                ? new(Input[1..^1], Buffer, Length)
                : this;

        [Pure]
        private readonly Parser IpV4V6()
        {
            if (Failure) return None();

            var isIp6 = Input.StartsWith("IPV6:".AsSpan(), StringComparison.OrdinalIgnoreCase);
            var dots = 0;
            var len = Length;
            Buffer[len++] = '[';

            var (ch, index, ipLen) = Next(isIp6 ? 4 : -1, len);

            // Strip comments
            while (index < Input.Length)
            {
                dots += ch is Dot ? 1 : 0;
                (ch, index, ipLen) = Next(index, ipLen);
                if (ipLen is NoMatch or TotalLength) return None();
            }

            var str = Buffer[len..ipLen].ToString();

            if (IPAddress.TryParse(str, out var ip) && IsValid(ip))
            {
                str = ip.AddressFamily == AddressFamily.InterNetworkV6
                    ? $"IPv6:{ip}"
                    : ip.ToString();

                for (var i = 0; i < str.Length; i++)
                {
                    Buffer[len++] = str[i];
                }
                len = Length + str.Length + 1;
                Buffer[len++] = ']';

                return new(Input, Buffer[..len], len);
            }
            else return None();

            bool IsValid(IPAddress ip)
                => ip.AddressFamily == AddressFamily.InterNetworkV6
                || (ip.AddressFamily == AddressFamily.InterNetwork
                    && !isIp6
                    && dots == 3);
        }

        [Pure]
        private readonly (char Ch, int Index, int Length) Next(int index, int length, bool lower = false)
        {
            var comment = false;

            while (++index < Input.Length)
            {
                var ch = Input[index];
                switch (ch)
                {
                    case '(':
                        if (comment) return (default, index, NoMatch);
                        else { comment = true; }
                        break;

                    case ')':
                        if (!comment) return (default, index, NoMatch);
                        else { comment = false; }
                        break;

                    default:
                        if (!comment)
                        {
                            Buffer[length] = lower ? char.ToLowerInvariant(ch) : ch;
                            return (ch, index, length + 1);
                        }
                        break;
                }
            }
            return (default, index, length);
        }

        [Pure]
        private readonly int QuoteLength()
        {
            var escaped = false;
            var len = 0;

            if (Input[0] is not Quote) return NoMatch;

            Buffer[len++] = Quote;

            // there should at least be one char after.
            for (var i = 1; i < Input.Length - 1; i++)
            {
                var ch = Input[i];

                // Copy the local while it could fit.
                if (len < PartLength) { Buffer[len++] = ch; }

                if (!escaped && ch == Quote) return i + 1;

                escaped = ch is '\\' && !escaped;
            }
            return NoMatch;
        }
    }
}
