using System.Reflection;
using System.Security.Claims;
using static System.Linq.Expressions.Expression;

namespace Qowaiv.Security.Claims;

[DebuggerDisplay("{DebuggerDisplay}")]
internal readonly record struct ClaimInfo(Func<Claim, Claim> Converts, params string[] ClaimTypes)
{
    /// <summary>Indicates to contain actual info.</summary>
    public bool HasValue => ClaimTypes is { Length: > 0 };

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => HasValue
        ? $"{Converts}, [{string.Join(", ", ClaimTypes)}]"
        : "{empty}";

    /// <summary>
    /// Tries to build a convert method for the claim.
    /// </summary>
    /// <param name="type">
    /// Type to create a convert function for.
    /// </param>
    /// <returns>
    /// A result containing the convert function and claim types if resolvable,
    /// otherwise empty.
    /// </returns>
    [Pure]
    public static ClaimInfo Create(Type type)
        => type is { IsAbstract: false }
        && typeof(Claim).IsAssignableFrom(type)
        && type.GetCustomAttributes<ClaimTypeAttribute>(false).ToArray() is { Length: > 0 } attributes
        && (TryConvert(type) ?? TryCtor(type)) is { } convert
            ? new ClaimInfo(convert, [.. attributes.Select(a => a.Type)])
            : default;

    /// <summary>Creates a function that can execute the conversion.</summary>
    /// <remarks>
    /// An expression of the following structure:
    /// <code>
    /// c => TClaim.Convert(c);
    /// </code>.
    /// </remarks>
    [Pure]
    private static Func<Claim, Claim>? TryConvert(Type type)
        => type.GetMethod(
            name: nameof(Convert),
            bindingAttr: BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: [typeof(Claim)],
            modifiers: null) is { } convert && convert.ReturnType == typeof(Claim)
                ? (Func<Claim, Claim>)convert.CreateDelegate(typeof(Func<Claim, Claim>))
                : null;

    /// <summary>Creates a function that can execute the conversion.</summary>
    /// <remarks>
    /// An expression of the following structure:
    /// <code>
    /// c => c is TClaim ? c : new TClaim(c);
    /// </code>.
    /// </remarks>
    [Pure]
    private static Func<Claim, Claim>? TryCtor(Type type)
    {
        if (type.GetConstructor(
            bindingAttr: BindingFlags.Public | BindingFlags.Instance,
            binder: null,
            types: [typeof(Claim)],
            modifiers: null) is not { } info) return null;

        var para = Parameter(typeof(Claim), "c");
        var ctor = Convert(New(info, para), typeof(Claim));
        var body = Condition(TypeIs(para, type), para, ctor);
        return Lambda<Func<Claim, Claim>>(body, para).Compile();
    }
}
