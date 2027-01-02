using Qowaiv.Validation.DataAnnotations.Reflection;
using System.Reflection;

namespace Qowaiv.Validation.DataAnnotations;

/// <summary>Store of resolved <see cref="MemberAnnotations"/>.</summary>
internal sealed class AnnotationStore
{
    private static readonly AttributeSorter Sorter = new();
    private readonly ConcurrentDictionary<Type, TypeAnnotations?> Annotations;
    private readonly ConcurrentDictionary<Type, TypeAnnotations?> Items = [];

    /// <summary>Initializes a new instance of the <see cref="AnnotationStore"/> class.</summary>
    public AnnotationStore() => Annotations = new ConcurrentDictionary<Type, TypeAnnotations?>(
    [
        None<string>(),
        None<decimal>(),
        None<Guid>(),
#if NET6_0_OR_GREATER
        None<DateOnly>(),
        None<TimeOnly>(),
#endif
        None<DateTime>(),
        None<DateTimeOffset>(),
        None<Version>(),

        ..typeof(Date).Assembly.GetExportedTypes().Where(tp => tp.IsValueType).Select(None),
    ]);

    /// <summary>Gets the annotations for the type, allocating the visited set only on a cache miss.</summary>
    [Pure]
    public TypeAnnotations? Get(Type type) => type switch
    {
        var t when LackAnnotations(t) => null,
        var t when Annotations.TryGetValue(t, out var annotations) => annotations,
        var t when Nullable.GetUnderlyingType(t) is { } underlying => Get(underlying),
        _ => Get(type, []),
    };

    /// <summary>Gets the annotations that apply to all items of the enumerable type.</summary>
    /// <remarks>
    /// That is only the case for a sealed item type. Otherwise (or without
    /// annotations), <see langword="null" /> is returned, and the items are resolved per item.
    /// The outcome is stored, as resolving the item type allocates.
    /// </remarks>
    [Pure]
    public TypeAnnotations? GetItems(Type enumerable)
    {
        if (!Items.TryGetValue(enumerable, out var items))
        {
            items = enumerable.GetEnumerableType() is { } item
                && Get(item) is { CheckInheritance: false } annotations
                    ? annotations
                    : null;

            Items[enumerable] = items;
        }
        return items;
    }

    /// <summary>Gets the annotations for the type, annotating it if not stored yet.</summary>
    /// <remarks>
    /// The annotations of a nullable value type are those of its underlying type,
    /// as a boxed nullable value type is its underlying value.
    /// </remarks>
    [Pure]
    public TypeAnnotations? Get(Type type, HashSet<Type> visited) => type switch
    {
        var t when LackAnnotations(t) => null,
        var t when Annotations.TryGetValue(t, out var annotations) => annotations,
        var t when Nullable.GetUnderlyingType(t) is { } underlying => Get(underlying, visited),
        var t when t.GetArrayElementType() is { } element => AnnotateCollection(t, element, visited),
        var t when visited.Add(t) => Annotate(t, visited),
        _ => null,
    };

    /// <summary>Annotates an array (like) type, based on the annotations of its elements.</summary>
    [Pure]
    private TypeAnnotations? AnnotateCollection(Type type, Type element, HashSet<Type> visited)
    {
        var annotations = CollectionAnnotations(element, visited);

        if (!IsInProgress(element, visited))
        {
            Annotations[type] = annotations;
        }
        return annotations;
    }

    [Pure]
    private TypeAnnotations? CollectionAnnotations(Type element, HashSet<Type> visited)
        => Get(element, visited) is { }
            ? Collection(IsNotCircular(element, visited))
            : null;

    [Pure]
    private ArrayAnnotations ResolveTypeAnnotations(Member info, bool validatesAsArray, HashSet<Type> visited)
        => (validatesAsArray && info.MemberType != typeof(string)) switch
         {
             true when (info.MemberType.GetArrayElementType() ?? info.MemberType.GetEnumerableType()) is { } element
                => new(CollectionAnnotations(element, visited), element),

             true when typeof(IEnumerable).IsAssignableFrom(info.MemberType)
                => new(Collection(notCircular: false), null),

             _ => new(Get(info.MemberType, visited), info.MemberType, false),
         };

    [Pure]
    private TypeAnnotations? Annotate(Type type, HashSet<Type> visited)
    {
        var annotations = type.GetCustomAttribute<SkipValidationAttribute>() is null
            ? Resolve(type, visited)
            : null;

        // Once stored, the type is no longer in progress.
        Annotations[type] = annotations;
        visited.Remove(type);
        return annotations;
    }

    [Pure]
    private TypeAnnotations? Resolve(Type type, HashSet<Type> visited)
    {
        MemberAnnotations[] members =
        [
            .. type
            .GetPublicInstanceMembers()
            .Where(Include)
            .Select(i => Annotate(i, visited))
            .OfType<MemberAnnotations>(),
        ];

        var checks = AnnotationCheck.New(type) | (members is { Length: 0 } ? default : AnnotationChecks.Members);

        // for sealed types we have to check if the enumerable types are annotatable.
        // As for members, a cyclic reference has no annotations (yet), but its
        // annotations are resolved via the store at runtime.
        if (!checks.HasFlag(AnnotationChecks.Enumerable)
            && type.GetEnumerableType() is { } enumType
            && (Get(enumType, visited) is { } || IsInProgress(enumType, visited)))
        {
            checks |= AnnotationChecks.Enumerable;
        }

        var notCircular = members.All(m => m.NotCircular)
            && (!checks.HasFlag(AnnotationChecks.Enumerable) || ItemsAreNotCircular(type, visited));

        return (members.Length, checks) switch
        {
            (0, AnnotationChecks.None) => null,
            (0, AnnotationChecks.Enumerable) => Collection(notCircular),
            _ => new TypeAnnotations(notCircular ? checks | AnnotationChecks.NotCircular : checks, members),
        };
    }

    [Pure]
    private MemberAnnotations? Annotate(Member info, HashSet<Type> visited)
    {
        List<ValidationAttribute> attributes = [];
        DisplayAttribute? display = null;
        var required = false;
        var validatesAsArray = false;
        var skipRequired = info.MemberType.IsNonNullableValueType();

        foreach (var attr in info.GetCustomAttributes())
        {
            switch (attr)
            {
                case SkipValidationAttribute: return null;
                case OptionalAttribute: required = true; break;
                case ValidatesAsArrayAttribute: validatesAsArray = true; break;
                case RequiredAttribute req:
                    // The default [Required] will always return true for value types so can be skipped.
                    if (!skipRequired || req.GetType() != typeof(RequiredAttribute))
                    {
                        required = true;
                        attributes.Add(req);
                    }
                    break;
                case ValidationAttribute val: attributes.Add(val); break;
                case DisplayAttribute d: display = d; break;
            }
        }
        if (!required && info.GetRequiredMemberAttribute() is { } member)
        {
            attributes.Insert(0, member);
        }
        attributes.Sort(Sorter);

        var (typeAnnotations, notCircularType, isArrayLike) = ResolveTypeAnnotations(info, validatesAsArray, visited);
        var checks = typeAnnotations?.Checks ?? default;

        // A cyclic reference (the member type is being annotated higher up the call stack)
        // has no annotations (yet), but the member should not be dropped: at runtime the
        // annotations are resolved via the store, so its nested members are validated.
        return checks != AnnotationChecks.None || attributes is { Count: > 0 } || (notCircularType is { } inProgress && IsInProgress(inProgress, visited))
            ? new(Extend(checks, notCircularType, isArrayLike), typeAnnotations, info.Name, display, attributes.ToArray(), info.Get)
            : null;

        AnnotationChecks Extend(AnnotationChecks checks, Type? type, bool asArray)
        {
            // Whether the member value can be circular is decided by the
            // member type, not (just) by the annotations of that type.
            checks &= ~AnnotationChecks.NotCircular;

            if (info.IsSafe)
                checks |= AnnotationChecks.IsSafe;
            if (asArray || IsFixedType(type))
                checks |= AnnotationChecks.FixedType;
            if (IsNotCircular(type, visited))
                checks |= AnnotationChecks.NotCircular;
            if (RequiresInitialization(info.MemberType))
                checks |= AnnotationChecks.Initialized;
            return checks;
        }
    }

    /// <summary>Gets a value indicating whether the type is currently being annotated
    /// higher up the call stack (a cyclic reference), and thus not stored (yet).</summary>
    /// <remarks>
    /// The visited types are the ones being annotated, as they are removed once
    /// stored. Checking the store instead is not reliable, as other threads
    /// might store a type meanwhile.
    /// </remarks>
    [Pure]
    private static bool IsInProgress(Type type, HashSet<Type> visited) => type switch
    {
        _ when type.GetArrayElementType() is { } element => IsInProgress(element, visited),
        _ when Nullable.GetUnderlyingType(type) is { } underlying => IsInProgress(underlying, visited),
        _ => !LackAnnotations(type) && visited.Contains(type),
    };

    [Pure]
    private static bool IsFixedType(Type? type)
        => type is { IsGenericParameter: false }
        && (type.IsNonNullableValueType() || (!type.IsArray && type.IsSealed));

    /// <summary>Gets a value indicating whether the default value of the (struct) type is not initialized.</summary>
    /// <remarks>
    /// That is the case for <see cref="ArraySegment{T}"/> and <c>ImmutableArray&lt;T&gt;</c>
    /// (nullable or not): enumerating their default value throws.
    /// </remarks>
    [Pure]
    private static bool RequiresInitialization(Type type)
        => (Nullable.GetUnderlyingType(type) ?? type) is { IsValueType: true } valueType
        && valueType.GetArrayElementType() is { };

    /// <summary>Gets a value indicating whether a value of the (declared) type can not contain a circular structure.</summary>
    /// <remarks>
    /// A value of a type that is not sealed can be of any derived type, so it
    /// could always contain a circular structure.
    /// </remarks>
    [Pure]
    private bool IsNotCircular(Type? type, HashSet<Type> visited) => type switch
    {
        null => false,
        _ when type.GetArrayElementType() is { } element => IsNotCircular(element, visited),
        _ when LackAnnotations(type) => true,
        _ when !IsFixedType(type) => false,
        _ when Get(type, visited) is { } annotations => annotations.NotCircular,
        _ => !IsInProgress(type, visited),
    };

    /// <summary>Gets a value indicating whether the items of the type can not contain a circular structure.</summary>
    [Pure]
    private bool ItemsAreNotCircular(Type type, HashSet<Type> visited)
        => !typeof(IEnumerable).IsAssignableFrom(type)
        || (type.GetEnumerableTypes() is { Length: > 0 } items
        && Array.TrueForAll(items, item => IsNotCircular(item, visited)));

    [Pure]
    private static TypeAnnotations Collection(bool notCircular)
        => notCircular ? TypeAnnotations.NotCircularCollection : TypeAnnotations.SealedCollection;

    [Pure]
    private static bool LackAnnotations(Type type)
        => IsSimple(type)
        || (Nullable.GetUnderlyingType(type) is { } nulable && LackAnnotations(nulable));

    [Pure]
    private static bool IsSimple(Type type)
        => type.IsPrimitive
        || type.IsEnum
        || type.IsPointer;

    [Pure]
    private static bool Include(Member member)
        => member.CanRead
        && member.IsNotIndexed
        && !Exclude(member);

    /// <summary>Gets a value indicating whether the member should be excluded from validation.</summary>
    [Pure]
    private static bool Exclude(Member member)
        => DeclaredByDotNet(member)
        || IsEnumeratorCurrent(member);

    /// <summary>Exclude <see cref="IEnumerator.Current" />.</summary>
    /// <remarks>
    /// It can be pratical for collections/enumerables to also implement
    /// <see cref="IEnumerator"/>. When doing so, Validating <see cref="IEnumerator.Current" />
    /// should still be skipped.
    /// </remarks>
    [Pure]
    private static bool IsEnumeratorCurrent(Member member)
        => member is { Name: "Current", DeclaringType: { } type }
        && typeof(IEnumerator).IsAssignableFrom(type);

    /// <summary>Gets a value indicating whether the member is declared by a .NET type (in the System namespace, or one of its sub namespaces).</summary>
    [Pure]
    private static bool DeclaredByDotNet(Member member)
        => member.DeclaringType is { Namespace: { } ns } type
        && (ns is "System" || ns.StartsWith("System.", StringComparison.Ordinal))
        && type != typeof(DictionaryEntry)
        && !(type.IsGenericType && type.GetGenericTypeDefinition() == typeof(KeyValuePair<,>));

    [Pure]
    private static KeyValuePair<Type, TypeAnnotations?> None<T>() => new(typeof(T), null);

    [Pure]
    private static KeyValuePair<Type, TypeAnnotations?> None(Type tp) => new(tp, null);

    private sealed class AttributeSorter : IComparer<ValidationAttribute>
    {
        [Pure]
        public int Compare(ValidationAttribute? x, ValidationAttribute? y)
            => (y is RequiredAttribute).CompareTo(x is RequiredAttribute);
    }
}
