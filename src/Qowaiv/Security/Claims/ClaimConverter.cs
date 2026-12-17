using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Claims;
using static System.Linq.Expressions.Expression;

namespace Qowaiv.Security.Claims;

/// <summary>
/// A converter that maps a claim type to a function that converts a non-generic
/// <see cref="Claim"/> into a typed one.
/// </summary>
/// <remarks>
/// Each claim type maps to a single converter. Typed claims are registered by
/// decorating them with <see cref="ClaimTypeAttribute"/> and providing a public
/// constructor that accepts a <see cref="Claim"/>. When multiple typed claims
/// claim the same type, define a dedicated <see cref="ClaimConverter"/> instead
/// of relying on discovery order.
/// </remarks>
[Mutable]
public sealed class ClaimConverter : IReadOnlyDictionary<string, Func<Claim, Claim>>
{
    /// <summary>
    /// A global singleton instance of the <see cref="ClaimConverter"/>,
    /// initialized with all built-in typed claims and supplemented with typed
    /// claims found in the assemblies that are loaded on first access (except
    /// <c>Qowaiv</c>, <c>System.*</c>, and <c>Microsoft.*</c>).
    /// </summary>
    public static ClaimConverter Global { get; } = new([]);

    /// <summary>Initializes a new instance of the <see cref="ClaimConverter"/> class with all built-in typed claims.</summary>
    public ClaimConverter() : this(null) { }

    private ClaimConverter(ConcurrentDictionary<string, byte>? assemblies) => Assemblies = assemblies;

    /// <inheritdoc />
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IEnumerable<string> Keys => GetConverters().Keys;

    /// <inheritdoc />
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IEnumerable<Func<Claim, Claim>> Values => GetConverters().Values;

    /// <inheritdoc />
    public int Count => Converters.Count;

    /// <inheritdoc />
    public Func<Claim, Claim> this[string key] => GetConverters()[key];

    /// <summary>Converts a claim to a typed claim if possible.</summary>
    /// <param name="claim">
    /// The <see cref="Claim"/> to convert.
    /// </param>
    /// <returns>
    /// The typed claim registered for <see cref="Claim.Type"/>, or the original
    /// claim when no converter is registered. Already typed claims are returned
    /// as-is.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="claim"/> is null.</exception>
    [Pure]
    public Claim Convert(Claim claim)
        => GetConverters().TryGetValue(Guard.NotNull(claim).Type, out var converter)
            ? converter(claim)
            : claim;

    /// <summary>Adds a typed claim type to the <see cref="ClaimConverter"/>.</summary>
    /// <param name="type">
    /// The type to add. It must be a non-abstract <see cref="Claim"/> type with
    /// a public constructor accepting a <see cref="Claim"/> and at least one
    /// <see cref="ClaimTypeAttribute"/>.
    /// </param>
    /// <returns>
    /// true when the type was added; otherwise false.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is null.</exception>
    [CollectionMutation]
    public bool Add(Type type)
        => Add(Guard.NotNull(type), @override: true);

    [CollectionMutation]
    private bool Add(Type type, bool @override)
    {
        if (type is { IsAbstract: false } &&
           typeof(Claim).IsAssignableFrom(type) &&
           type.GetConstructor(BindingFlags.Public | BindingFlags.Instance, binder: null, [typeof(Claim)], modifiers: null) is { } ctor &&
           type.GetCustomAttributes<ClaimTypeAttribute>(false).ToArray() is { Length: > 0 } attributes)
        {
            var converter = Converter(ctor);
            foreach (var attr in attributes)
            {
                if (@override)
                {
                    Converters[attr.Type] = converter;
                }
                else
                {
                    Converters.TryAdd(attr.Type, converter);
                }
            }
            return true;
        }
        else return false;
    }

    /// <summary>Adds a range of types to the <see cref="ClaimConverter" />.</summary>
    /// <param name="types">
    /// The types to add.
    /// </param>
    [FluentSyntax]
    public ClaimConverter AddRange(params IEnumerable<Type> types)
    {
        Guard.NotNull(types);

        foreach (var type in types)
        {
            Add(type);
        }
        return this;
    }

    /// <summary>
    /// Adds all applicable types defined by the provided <see cref="Assembly" />s
    /// to the <see cref="ClaimConverter" />.
    /// </summary>
    /// <param name="assemblies">
    /// The assemblies to add.
    /// </param>
    [FluentSyntax]
    public ClaimConverter Add(params IEnumerable<Assembly> assemblies)
    {
        Guard.NotNull(assemblies);

        foreach (var assembly in assemblies)
        {
            AddRange(LoadableTypes(assembly));
        }
        return this;
    }

    /// <summary>Gets the types of the assembly that could be loaded.</summary>
    [Pure]
    private static IEnumerable<Type> LoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            return e.Types.OfType<Type>();
        }
    }

    /// <summary>Creates a function that can execute the conversion.</summary>
    /// <remarks>
    /// An expression of the following structure:
    /// <code>
    /// c => c is TClaim ? c : new TClaim(c);
    /// </code>.
    /// </remarks>
    [Pure]
    private static Func<Claim, Claim> Converter(ConstructorInfo info)
    {
        var para = Parameter(typeof(Claim), "c");
        var ctor = Expression.Convert(New(info, para), typeof(Claim));
        var body = Condition(TypeIs(para, info.DeclaringType!), para, ctor);
        return Lambda<Func<Claim, Claim>>(body, para).Compile();
    }

    /// <inheritdoc />
    [Pure]
    public bool ContainsKey(string key) => Converters.ContainsKey(key);

    /// <inheritdoc />
    [Pure]
    public bool TryGetValue(string key, [NotNullWhen(true)] out Func<Claim, Claim> value)
    {
        if (GetConverters().TryGetValue(key, out var converter))
        {
            value = converter;
            return true;
        }
        value = null!;
        return false;
    }

    [Impure]
    private ConcurrentDictionary<string, Func<Claim, Claim>> GetConverters()
    {
        if (Assemblies is null) return Converters;

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (Exclude(assembly) || !Assemblies.TryAdd(assembly.GetName().Name!, 0)) continue;

            foreach (var type in LoadableTypes(assembly))
            {
                Add(type, @override: false);
            }
        }

        return Converters;
    }

    [Pure]
    private static bool Exclude(Assembly assembly)
        => assembly.IsDynamic
        || assembly.GetName().Name is not { Length: > 0 } name
        || (name is "Qowaiv" or "netstandard" || name.StartsWith("System.", StringComparison.Ordinal) || name.StartsWith("Microsoft.", StringComparison.Ordinal));

    [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
    private readonly ConcurrentDictionary<string, Func<Claim, Claim>> Converters = new()
    {
        [ClaimTypes.Country] /*....*/ = CountryClaim.Convert,
        ["country"] /*.............*/ = CountryClaim.Convert,

        [ClaimTypes.DateOfBirth]/*.*/ = DateOfBirthClaim.Convert,
        ["birthdate"] /*...........*/ = DateOfBirthClaim.Convert,

        [ClaimTypes.Email] /*......*/ = EmailClaim.Convert,
        ["email"] /*...............*/ = EmailClaim.Convert,

        ["locale"] /*..............*/ = LocalityClaim.Convert,

        [ClaimTypes.PostalCode] /*.*/ = PostalCodeClaim.Convert,
        ["postal_code"] /*.........*/ = PostalCodeClaim.Convert,
    };

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly ConcurrentDictionary<string, byte>? Assemblies;

    /// <inheritdoc />
    [Pure]
    public IEnumerator<KeyValuePair<string, Func<Claim, Claim>>> GetEnumerator() => Converters.GetEnumerator();

    /// <inheritdoc />
    [Pure]
    [ExcludeFromCodeCoverage/* Justification = "Legacy non-generic interface." */]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
