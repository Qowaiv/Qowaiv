#pragma warning disable CS9264 // Value is lazy loaded

using System.Reflection;
using System.Security.Claims;

namespace Qowaiv.Security.Claims;

/// <summary>Represents a claim with a typed value.</summary>
/// <typeparam name="TValue">
/// The type of the claim value.
/// </typeparam>
public abstract class Claim<TValue> : Claim where TValue : notnull
{
    /// <summary>Initializes a new instance of the <see cref="Claim{TValue}"/> class.</summary>
    /// <param name="type">The claim type.</param>
    /// <param name="value">The claim value.</param>
    /// <param name="valueType">The claim value type. If this parameter is null, then <see cref="ClaimValueTypes.String"/> is used.</param>
    /// <param name="issuer">The claim issuer. If this parameter is empty or null, then <see cref="ClaimsIdentity.DefaultIssuer"/> is used.</param>
    /// <param name="originalIssuer">The original issuer of this claim. If this parameter is empty or null, then originalIssuer == issuer.</param>
    /// <param name="subject">The subject that this claim describes.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> or <paramref name="value"/> is null.</exception>
    /// <seealso cref="ClaimsIdentity"/>
    /// <seealso cref="ClaimTypes"/>
    /// <seealso cref="ClaimValueTypes"/>
    protected Claim(
        string type,
        string value,
        string? valueType,
        string? issuer,
        string? originalIssuer,
        ClaimsIdentity? subject) : base(type, value, valueType, issuer, originalIssuer, subject) { }

    /// <summary>Initializes a new instance of the <see cref="Claim{TValue}"/> class.</summary>
    /// <param name="claim">
    /// The claim to base this claim on.
    /// </param>
    protected Claim(Claim claim)
        : base(Guard.NotNull(claim).Type, claim.Value, claim.ValueType, claim.Issuer, claim.OriginalIssuer, claim.Subject) { }

    /// <summary>Initializes a new instance of the <see cref="Claim{TValue}"/> class.</summary>
    /// <param name="type">The claim type.</param>
    /// <param name="value">The claim value.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> or <paramref name="value"/> is null.</exception>
    /// <remarks>
    /// <see cref="Claim.Issuer"/> is set to <see cref="ClaimsIdentity.DefaultIssuer"/>,
    /// <see cref="Claim.ValueType"/> is set to <see cref="ClaimValueTypes.String"/>,
    /// <see cref="Claim.OriginalIssuer"/> is set to <see cref="ClaimsIdentity.DefaultIssuer"/>, and
    /// <see cref="Claim.Subject"/> is set to null.
    /// </remarks>
    /// <seealso cref="ClaimsIdentity"/>
    /// <seealso cref="ClaimTypes"/>
    /// <seealso cref="ClaimValueTypes"/>
    protected Claim(string type, string value)
        : base(type, value) { }

    /// <summary>Initializes a new instance of the <see cref="Claim{TValue}"/> class.</summary>
    /// <param name="type">The claim type.</param>
    /// <param name="value">The claim value.</param>
    /// <param name="valueType">The claim value type.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> or <paramref name="value"/> is null.</exception>
    /// <remarks>
    /// <see cref="Claim.Issuer"/> is set to <see cref="ClaimsIdentity.DefaultIssuer"/>,
    /// <see cref="Claim.OriginalIssuer"/> is set to <see cref="ClaimsIdentity.DefaultIssuer"/>,
    /// and <see cref="Claim.Subject"/> is set to null.
    /// </remarks>
    /// <seealso cref="ClaimsIdentity"/>
    /// <seealso cref="ClaimTypes"/>
    /// <seealso cref="ClaimValueTypes"/>
    protected Claim(string type, string value, string? valueType)
        : base(type, value, valueType) { }

    /// <summary>Initializes a new instance of the <see cref="Claim{TValue}"/> class.</summary>
    /// <param name="type">The claim type.</param>
    /// <param name="value">The claim value.</param>
    /// <param name="valueType">The claim value type. If this parameter is empty or null, then <see cref="ClaimValueTypes.String"/> is used.</param>
    /// <param name="issuer">The claim issuer. If this parameter is empty or null, then <see cref="ClaimsIdentity.DefaultIssuer"/> is used.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> or <paramref name="value"/> is null.</exception>
    /// <remarks>
    /// <see cref="Claim.OriginalIssuer"/> is set to value of the <paramref name="issuer"/> parameter,
    /// <see cref="Claim.Subject"/> is set to null.
    /// </remarks>
    /// <seealso cref="ClaimsIdentity"/>
    /// <seealso cref="ClaimTypes"/>
    /// <seealso cref="ClaimValueTypes"/>
    protected Claim(string type, string value, string? valueType, string? issuer)
        : base(type, value, valueType, issuer, issuer) { }

    /// <summary>Initializes a new instance of the <see cref="Claim{TValue}"/> class.</summary>
    /// <param name="type">The claim type.</param>
    /// <param name="value">The claim value.</param>
    /// <param name="valueType">The claim value type. If this parameter is null, then <see cref="ClaimValueTypes.String"/> is used.</param>
    /// <param name="issuer">The claim issuer. If this parameter is empty or null, then <see cref="ClaimsIdentity.DefaultIssuer"/> is used.</param>
    /// <param name="originalIssuer">The original issuer of this claim. If this parameter is empty or null, then originalIssuer == issuer.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> or <paramref name="value"/> is null.</exception>
    /// <remarks>
    /// <see cref="Claim.Subject"/> is set to null.
    /// </remarks>
    /// <seealso cref="ClaimsIdentity"/>
    /// <seealso cref="ClaimTypes"/>
    /// <seealso cref="ClaimValueTypes"/>
    protected Claim(string type, string value, string? valueType, string? issuer, string? originalIssuer)
        : base(type, value, valueType, issuer, originalIssuer) { }

    /// <summary>Deconstructs the claim into its type and value.</summary>
    /// <param name="type">
    /// The type of the <see cref="Claim{TValue}" />.
    /// </param>
    /// <param name="value">
    /// The value of the <see cref="Claim{TValue}" />.
    /// </param>
    public void Deconstruct(out string type, out TValue value)
    {
        type = Type;
        value = Value;
    }

    /// <summary>The raw <see cref="string"/> <see cref="Claim"/> value.</summary>
    /// <remarks>
    /// This allows access to <see cref="Claim.Value" /> without having to cast
    /// to the non-generic base type.
    /// </remarks>
    public string Raw => base.Value;

    /// <summary>true if the value has been successfully initialized.</summary>
    public bool HasValue
    {
        get
        {
            _ = Value;
            return state is State.HasValue;
        }
    }

    /// <summary>The (typed) value of the <see cref="Claim{TValue}" />.</summary>
    /// <remarks>
    /// The value is converted from <see cref="Raw"/> on first access. A value
    /// that cannot be converted results in <c>default</c> and sets
    /// <see cref="HasValue"/> to false.
    /// </remarks>
    public new TValue Value
    {
        get
        {
            if (state is State.Uninitialized)
            {
                if (TryConvert(out var init))
                {
                    field = init;
                    state = State.HasValue;
                }
                else
                {
                    field = default!;
                    state = State.Invalid;
                }
            }
            return field;
        }

        protected init
        {
            state = State.HasValue;
            field = value;
        }
    }

    /// <summary>Tries to convert the <see cref="Raw"/> into a (typed) <see cref="Value"/>.</summary>
    /// <remarks>
    /// The default implementation tries, in order: a string value, JSON
    /// deserialization, a static <c>TryParse(string, IFormatProvider, out TValue)</c>
    /// method, and a <see cref="TypeConverter"/> for <typeparamref name="TValue"/>.
    /// Override this method to provide a custom conversion; the result is cached.
    /// </remarks>
    protected virtual bool TryConvert(out TValue value)
        => TryString(out value)
        || TryJson(out value)
        || TryParse(out value)
        || TryTypeConverter(out value);

    /// <summary>Returns true if <typeparamref name="TValue"/> is <see cref="string"/>.</summary>
    private bool TryString(out TValue value)
    {
        if (typeof(TValue) == typeof(string))
        {
            value = (TValue)(object)Raw;
            return true;
        }
        else
        {
            value = default!;
            return false;
        }
    }

    /// <summary>Tries to deserialize the JSON <see cref="Raw"/> value into a (typed) <see cref="Value"/>.</summary>
    private bool TryJson(out TValue value)
    {
#if NETSTANDARD2_0
        value = default!;
        return ValueType is "JSON_NULL";
#else
        if (ValueType is JsonClaimValueTypes.Json or JsonClaimValueTypes.JsonArray)
        {
            try
            {
                value = System.Text.Json.JsonSerializer.Deserialize<TValue>(Raw)!;
                return true;
            }
            catch
            {
                value = default!;
                return false;
            }
        }
        else
        {
            value = default!;
            return ValueType is JsonClaimValueTypes.JsonNull;
        }
#endif
    }

    /// <summary>Tries to parse the <see cref="Raw"/> into a (typed) <see cref="Value"/>.</summary>
    private bool TryParse(out TValue value)
    {
        if (typeof(TValue).GetMethod(
            nameof(TryParse),
            BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: [typeof(string), typeof(IFormatProvider), typeof(TValue).MakeByRefType()],
            modifiers: null) is { } method && method.ReturnType == typeof(bool))
        {
            var args = new object?[] { Raw, CultureInfo.InvariantCulture, null };
            var result = (bool)method.Invoke(null, args)!;
            value = result && args[2] is TValue parsed ? parsed : default!;
            return result;
        }
        else
        {
            value = default!;
            return false;
        }
    }

    /// <summary>
    /// Tries to convert the <see cref="Raw"/> into a (typed) <see cref="Value"/>,
    /// using the <see cref="TypeConverter"/> defined on <typeparamref name="TValue"/>.
    /// </summary>
    private bool TryTypeConverter(out TValue value)
    {
        value = default!;
        if (TypeDescriptor.GetConverter(typeof(TValue)) is { } converter && converter.CanConvertFrom(typeof(string)))
        {
            try
            {
                value = (TValue)converter.ConvertFromInvariantString(null, Raw)!;
                return true;
            }
            catch { return false; }
        }
        else return false;
    }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private State state;

    private enum State
    {
        Invalid = -1,
        Uninitialized = 0,
        HasValue,
    }
}
