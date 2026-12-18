using System.Collections.Concurrent;
using System.Reflection;
using System.Security.Claims;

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
public sealed class ClaimConverter : IReadOnlyCollection<Type>
{
    /// <summary>
    /// A global singleton instance of the <see cref="ClaimConverter"/>,
    /// initialized with all built-in typed claims and supplemented with typed
    /// claims found in the assemblies that are loaded on first access (except
    /// <c>Qowaiv</c>, <c>System.*</c>, and <c>Microsoft.*</c>).
    /// </summary>
    public static ClaimConverter Global { get; } = new(true);

    [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
    private readonly ConcurrentDictionary<Type, ClaimInfo> Converters;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly ConcurrentDictionary<string, Func<Claim, Claim>> Types;

    /// <summary>Initializes a new instance of the <see cref="ClaimConverter"/> class with all built-in typed claims.</summary>
    public ClaimConverter() : this(false) { }

    private ClaimConverter(bool isGlobal)
    {
        Converters = new()
        {
            [typeof(CountryClaim)] /*.....*/ = new(CountryClaim.Convert, ClaimTypes.Country, "country"),
            [typeof(DateOfBirthClaim)] /*.*/ = new(DateOfBirthClaim.Convert, ClaimTypes.DateOfBirth, "birthdate"),
            [typeof(EmailClaim)] /*.......*/ = new(EmailClaim.Convert, ClaimTypes.Email, "email"),
            [typeof(LocalityClaim)] /*....*/ = new(LocalityClaim.Convert, "locale"),
            [typeof(PostalCodeClaim)] /*..*/ = new(PostalCodeClaim.Convert, ClaimTypes.PostalCode, "postal_code"),
        };

        Types = new(Converters.Values
            .SelectMany(r => r.ClaimTypes
                .Select(t => new KeyValuePair<string, Func<Claim, Claim>>(t, r.Converts))));

        if (isGlobal)
        {
            Add(AppDomain.CurrentDomain.GetAssemblies());
            AppDomain.CurrentDomain.AssemblyLoad += (_, args) => Add(args.LoadedAssembly);
        }
    }

    /// <inheritdoc />
    public int Count => Converters.Count;

    /// <summary>Returns true if the claim type is supported.</summary>
    /// <remarks>
    /// Based on the strongly typed <see cref="Claim" /> being registered.
    /// </remarks>
    [Pure]
    public bool Supports(Type claim) => Converters.ContainsKey(claim);

    /// <summary>Returns true if the claim type is supported.</summary>
    /// <remarks>
    /// Based <see cref="ClaimTypeAttribute" />s that deocrated the registered
    /// strongly typed base types.
    /// </remarks>
    [Pure]
    public bool Supports(string claimType) => Types.ContainsKey(claimType);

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
        => Types.TryGetValue(Guard.NotNull(claim).Type, out var converter)
            ? converter(claim)
            : claim;

    /// <summary>Converts a claim to a typed claim if possible.</summary>
    /// <param name="claim">
    /// The <see cref="Claim"/> to convert.
    /// </param>
    /// <typeparam name="TClaim">
    /// The type of the claim that is expected.
    /// </typeparam>
    /// <returns>
    /// The typed claim registered for <see cref="Claim.Type"/>, or the original
    /// claim when no converter is registered. Already typed claims are returned
    /// as-is.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="claim"/> is null.</exception>
    [Impure]
    public TClaim? Convert<TClaim>(Claim claim) where TClaim : Claim
        => TryAdd(typeof(TClaim), out _) is { HasValue: true } info
        && info.ClaimTypes.Contains(Guard.NotNull(claim).Type)
        && info.Converts(claim) is TClaim converted
            ? converted
            : null;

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
        => TryAdd(type, out var added) is { HasValue: true } && added;

    [Impure]
    internal ClaimInfo TryAdd(Type type, out bool added)
    {
        added = false;
        if (Converters.TryGetValue(type, out var info)) return info;
        if (ClaimInfo.Create(type) is { HasValue: true } result)
        {
            Converters[type] = result;
            foreach (var claimType in result.ClaimTypes)
            {
                Types[claimType] = result.Converts;
            }
            added = true;
            return result;
        }
        return default;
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

        foreach (var assembly in assemblies.Where(Include))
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

    [Pure]
    private static bool Include(Assembly assembly)
        => assembly is { IsDynamic: false }
        && assembly.GetName().Name is { Length: > 0 } name
        && name is not "Qowaiv" and not "netstandard"
        && !name.StartsWith("System.", StringComparison.Ordinal)
        && !name.StartsWith("Microsoft.", StringComparison.Ordinal);

    /// <inheritdoc />
    [Pure]
    public IEnumerator<Type> GetEnumerator() => Converters.Keys.GetEnumerator();

    /// <inheritdoc />
    [Pure]
    [ExcludeFromCodeCoverage/* Justification = "Legacy non-generic interface." */]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
