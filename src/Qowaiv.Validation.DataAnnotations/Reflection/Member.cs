using System.Linq.Expressions;
using System.Reflection;
using static System.Linq.Expressions.Expression;

namespace Qowaiv.Validation.DataAnnotations.Reflection;

internal abstract class Member
{
    /// <inheritdoc cref="MemberInfo.Name" />
    public abstract string Name { get; }

    /// <summary>Gets the type of the member.</summary>
    public abstract Type MemberType { get; }

    /// <summary>Indicates if the member can be read.</summary>
    public abstract bool CanRead { get; }

    /// <inheritdoc cref="MemberInfo.GetCustomAttributes(bool)" />
    [Pure]
    public abstract object[] GetCustomAttributes();

    /// <summary>Gets the compiled accessor of the member.</summary>
    public abstract Func<object, object?> Get { get; }

    /// <summary>Indicates that the members is indexed.</summary>
    public abstract bool IsNotIndexed { get; }

    /// <summary>Members that can safely be accessed to not need a try catch.</summary>
    public abstract bool IsSafe { get; }

    /// <inheritdoc cref="MemberInfo.DeclaringType" />
    public abstract Type? DeclaringType { get; }

    /// <inheritdoc cref="MemberInfo.GetCustomAttributesData()" />
    [Pure]
    public abstract IList<CustomAttributeData> GetCustomAttributesData();

    /// <summary>
    /// Get the <see cref="RequiredMemberAttribute"/> attribute instance for reference types
    /// that are not nullable and defined as required members.
    /// </summary>
    [Pure]
    public RequiredAttribute? GetRequiredMemberAttribute()
        => !MemberType.IsValueType
        && GetCustomAttributesData().Any(a => a.AttributeType.FullName == "System.Runtime.CompilerServices.RequiredMemberAttribute")
        && !IsNullable()
            ? RequiredMember
            : null;

    /// <summary>Gets a value indicating whether the member (type) is annotated as nullable.</summary>
    /// <remarks>
    /// The compiler decorates a member with [Nullable] when its annotation differs
    /// from the [NullableContext] of its declaring type (or the types that type is
    /// nested in). The first flag applies to the member type itself, the others to
    /// its type arguments and array elements.
    /// </remarks>
    [Pure]
    private bool IsNullable()
        => (NullableFlag(GetCustomAttributesData(), "System.Runtime.CompilerServices.NullableAttribute")
        ?? DeclaringTypes()
            .Select(type => NullableFlag(type.GetCustomAttributesData(), "System.Runtime.CompilerServices.NullableContextAttribute"))
            .FirstOrDefault(flag => flag is { }))
        is Annotated;

    [Pure]
    private IEnumerable<Type> DeclaringTypes()
    {
        for (var type = DeclaringType; type is { }; type = type.DeclaringType)
        {
            yield return type;
        }
    }

    /// <summary>Gets the first flag of the (compiler generated) nullable attribute, if decorated with it.</summary>
    [Pure]
    private static byte? NullableFlag(IEnumerable<CustomAttributeData> attributes, string name)
        => attributes.FirstOrDefault(attribute => attribute.AttributeType.FullName == name)?.ConstructorArguments is [{ Value: var value }]
            ? value switch
            {
                byte flag => flag,
                IReadOnlyList<CustomAttributeTypedArgument> { Count: > 0 } flags => (byte)flags[0].Value!,
                _ => null,
            }
            : null;

    /// <summary>The flag of a type annotated as nullable (<c>?</c>); 0 means oblivious, and 1 not annotated.</summary>
    private const byte Annotated = 2;

    private static readonly RequiredMemberAttribute RequiredMember = new();

    /// <summary>Gets a field member.</summary>
    [Pure]
    public static Member New(FieldInfo info) => new Field(info);

    /// <summary>Gets a property member.</summary>
    [Pure]
    public static Member New(PropertyInfo prop) => new Property(prop);

    private sealed class Field(FieldInfo info) : Member
    {
        private readonly FieldInfo Info = info;

        public override string Name => Info.Name;

        public override Type MemberType => Info.FieldType;

        public override bool CanRead => true;

        public override bool IsSafe => true;

        public override Type? DeclaringType => Info.DeclaringType;

        [Pure]
        public override object[] GetCustomAttributes() => Info.GetCustomAttributes(inherit: true);

        [Pure]
        public override IList<CustomAttributeData> GetCustomAttributesData() => Info.GetCustomAttributesData();

        [Pure]
        public override Func<object, object?> Get => field ??= Compile();

        [Pure]
        public override bool IsNotIndexed => true;

        [Pure]
        private Func<object, object?> Compile()
        {
            var obj = Parameter(typeof(object), "obj");
            var body = Convert(Expression.Field(Convert(obj, Info.DeclaringType!), Info), typeof(object));
            return Lambda<Func<object, object?>>(body, obj).Compile();
        }
    }

    private sealed class Property(PropertyInfo prop) : Member
    {
        private readonly PropertyInfo Info = prop;

        public override string Name => Info.Name;

        public override Type MemberType => Info.PropertyType;

        public override bool CanRead => Info.CanRead;

        public override bool IsSafe { get; } = prop.IsSimpleFieldAccessor;

        public override Type? DeclaringType => Info.DeclaringType;

        [Pure]
        public override object[] GetCustomAttributes() => Info.GetCustomAttributes(inherit: true);

        [Pure]
        public override IList<CustomAttributeData> GetCustomAttributesData() => Info.GetCustomAttributesData();

        [Pure]
        public override Func<object, object?> Get => Accessor ??= Compile();

        [Pure]
        public override bool IsNotIndexed => Info.GetIndexParameters() is not { Length: > 0 };

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private Func<object, object?>? Accessor;

        [Pure]
        private Func<object, object?> Compile()
        {
            var obj = Parameter(typeof(object), "obj");
            var body = Convert(
                Expression.Property(Convert(obj, Info.DeclaringType!), Info),
                typeof(object));
            return Lambda<Func<object, object?>>(body, obj).Compile();
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    [Validates(typeof(object))]
    private sealed class RequiredMemberAttribute : RequiredAttribute
    {
        [Pure]
        public override bool IsValid(object? value) => value is not null;
    }
}
