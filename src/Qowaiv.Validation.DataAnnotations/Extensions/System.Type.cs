using Qowaiv.Validation.DataAnnotations.Reflection;
using System.Reflection;

namespace System;

internal static class TypeExtensions
{
    extension(Type type)
    {
        [Pure]
        public IEnumerable<Member> GetPublicInstanceMembers() =>
        [
            .. type.GetProperties(BindingFlags.Instance | BindingFlags.Public).Select(Member.New),
            .. type.GetFields(BindingFlags.Instance | BindingFlags.Public).Select(Member.New),
        ];

        [Pure]
        public Type? GetEnumerableType() => IsGenericEnumerable(type)
            ? type.GetGenericArguments()[0]
            : type.GetInterfaces().FirstOrDefault(IsGenericEnumerable)?.GetGenericArguments()[0];

        /// <summary>Gets the item types of all implemented <see cref="IEnumerable{T}"/> interfaces.</summary>
        [Pure]
        public Type[] GetEnumerableTypes() =>
        [
            .. type
            .GetInterfaces()
            .Where(IsGenericEnumerable)
            .Select(iface => iface.GetGenericArguments()[0]),
        ];

        /// <summary>Gets the element type of an array, an <see cref="ArraySegment{T}"/> or an <c>ImmutableArray&lt;T&gt;</c>.</summary>
        /// <remarks>
        /// <c>ImmutableArray&lt;T&gt;</c> is matched by name, as System.Collections.Immutable
        /// is not part of netstandard2.0.
        /// </remarks>
        [Pure]
        public Type? GetArrayElementType() => type switch
        {
            { IsArray: true } => type.GetElementType(),
            { IsGenericType: true } when type.GetGenericTypeDefinition() is var definition
                && (definition == typeof(ArraySegment<>)
                || definition is { Name: "ImmutableArray`1", Namespace: "System.Collections.Immutable" })
                => type.GetGenericArguments()[0],
            _ => null,
        };

        /// <summary><see langword="true" /> if the type implements <see cref="IValidatableObject"/>.</summary>
        [Pure]
        public bool ImplementsIValidatableObject => typeof(IValidatableObject).IsAssignableFrom(type);

        /// <summary>Returns <see langword="true" /> for all value types except <see cref="Nullable{T}" />.</summary>
        [Pure]
        public bool IsNonNullableValueType()
            => type.IsValueType
            && (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(Nullable<>));

        /// <summary>Gets the decorated <see cref="ValidationAttribute"/>'s for the property.</summary>
        [Pure]
        public IEnumerable<ValidationAttribute> ValidationAttributes()
            => type.GetCustomAttributes<ValidationAttribute>(inherit: true);
    }

    [Pure]
    private static bool IsGenericEnumerable(Type iface)
        => iface.IsGenericType
        && iface.GetGenericTypeDefinition() == typeof(IEnumerable<>);
}
