namespace Qowaiv.Reflection;

public static partial class QowaivType
{
    extension(Type type)
    {
        /// <summary>Gets a C# formatted <see cref="string" /> representing the <see cref="Type" />.</summary>
        [Pure]
        public string ToCSharpString() => type.ToCSharpString(false);

        /// <summary>Gets a C# formatted <see cref="string" /> representing the <see cref="Type" />.</summary>
        /// <param name="withNamespace">
        /// Should the namespace be displayed or not.
        /// </param>
        [Pure]
        public string ToCSharpString(bool withNamespace)
        {
            Guard.NotNull(type);
            return withNamespace ? type.ToCSharpStringLong() : type.ToCSharpStringShort();
        }

        [Pure]
        private string ToCSharpStringShort()
        {
            if (ShortNames.TryGetValue(type, out var result))
            {
                return result;
            }

            lock (ShortNameLocker)
            {
                if (!ShortNames.TryGetValue(type, out result))
                {
                    result = new StringBuilder().AppendType(TypeInfo.New(type), false).ToString();
                    ShortNames.Add(type, result);
                }
            }

            return result;
        }

        [Pure]
        private string ToCSharpStringLong()
        {
            if (LongNames.TryGetValue(type, out var result))
            {
                return result;
            }

            lock (LongNameLocker)
            {
                if (!LongNames.TryGetValue(type, out result))
                {
                    result = new StringBuilder().AppendType(TypeInfo.New(type), true).ToString();
                    LongNames.Add(type, result);
                }
            }

            return result;
        }

        [Pure]
        private bool IsGenericTypeParameter()
            => type.IsGenericParameter && type.DeclaringMethod is null;
    }

    extension([NotNullIfNotNull(nameof(type))] Type? type)
    {
        [Pure]
        private TypeInfo? Info() => type is { } ? TypeInfo.New(type) : null;
    }

    extension(StringBuilder sb)
    {
        [FluentSyntax]
        private StringBuilder AppendType(TypeInfo type, bool withNamespace)
        {
            if (Primitives.TryGetValue(type.Type, out var primitive))
            {
                return sb.Append(primitive);
            }
            else if (type.NotNullable is { } notNullable)
            {
                return sb.AppendType(notNullable, withNamespace).Append('?');
            }
            else if (type.IsArray)
            {
                var array = new StringBuilder();

                do
                {
                    array.Append('[').Append(',', type.ArrayRank - 1).Append(']');
                    type = type.ElementType!;
                }
                while (type.IsArray);

                return sb.AppendType(type, withNamespace).Append(array);
            }
            else if (type.IsGenericTypeDefinition)
            {
                return sb
                    .AppendPrefix(type, withNamespace)
                    .Append(type.Name)
                    .Append('<')
                    .Append(',', type.GetGenericArguments().Length - 1)
                    .Append('>');
            }
            else if (type.GetGenericArguments() is { Length: > 0 } genericArguments)
            {
                sb.AppendPrefix(type, withNamespace)
                   .Append(type.Name)
                   .Append('<')
                   .AppendType(genericArguments[0], withNamespace);

                for (var i = 1; i < genericArguments.Length; i++)
                {
                    sb.Append(", ").AppendType(genericArguments[i], withNamespace);
                }
                return sb.Append('>');
            }
            else return sb.AppendPrefix(type, withNamespace).Append(type.Name);
        }

        /// <summary>Appends namespace and/or declaring type.</summary>
        [FluentSyntax]
        private StringBuilder AppendPrefix(TypeInfo type, bool withNamespace)
        {
            if (type.IsNestedType)
            {
                sb.AppendType(type.DeclaringType!, withNamespace).Append('.');
            }
            else if (withNamespace && !string.IsNullOrEmpty(type.Namespace))
            {
                sb.Append(type.Namespace).Append('.');
            }
            return sb;
        }
    }

    private static readonly Lock ShortNameLocker = new();
    private static readonly Lock LongNameLocker = new();

#pragma warning disable IDE0028 // Simplify collection initialization // not supported
    private static readonly ConditionalWeakTable<Type, string> ShortNames = new();
    private static readonly ConditionalWeakTable<Type, string> LongNames = new();
#pragma warning restore IDE0028 // Simplify collection initialization

    private static readonly FrozenDictionary<Type, string> Primitives = new Dictionary<Type, string>()
    {
        [typeof(void)] = "void",
        [typeof(object)] = "object",
        [typeof(string)] = "string",
        [typeof(char)] = "char",
        [typeof(bool)] = "bool",
        [typeof(byte)] = "byte",
        [typeof(sbyte)] = "sbyte",
        [typeof(short)] = "short",
        [typeof(ushort)] = "ushort",
        [typeof(int)] = "int",
        [typeof(uint)] = "uint",
        [typeof(long)] = "long",
        [typeof(ulong)] = "ulong",
        [typeof(float)] = "float",
        [typeof(double)] = "double",
        [typeof(decimal)] = "decimal",
    }
    .ToFrozenDictionary();

    private sealed class TypeInfo
    {
        private TypeInfo(Type type, Type[] genericArgs)
        {
            Type = type;
            GenericTypeArguments =
            [
                .. genericArgs
                .Select(New)
                .Take(type.GetGenericArguments().Length),
            ];
            DeclaringType = IsNestedType && type.DeclaringType is { } declaring
                ? new(declaring, genericArgs)
                : null;
        }

        public Type Type { get; }

        public TypeInfo[] GenericTypeArguments { get; }

        /// <remarks>
        /// Replaces generic definitions with actual choices of the nested type.
        /// </remarks>
        public TypeInfo? DeclaringType { get; }

        public int ArrayRank => IsArray ? Type.GetArrayRank() : -1;

        public bool IsArray => Type.IsArray;

        public bool IsGenericTypeDefinition
            => GetGenericArguments() is { Length: > 0 } args
            && args.All(a => a.Type.IsGenericTypeParameter());

        /// <summary>A Nested type but not a generic parameter.</summary>
        public bool IsNestedType => Type.IsNested && !Type.IsGenericParameter;

        public TypeInfo? ElementType => Type.GetElementType().Info();

        [Pure]
        public TypeInfo[] GetGenericArguments()
            => DeclaringType is { } declaring && Type.IsNested
#if NETSTANDARD2_0
                ? [.. GenericTypeArguments.Skip(declaring.GenericTypeArguments.Length)]
#else
                ? GenericTypeArguments[declaring.GenericTypeArguments.Length..]
#endif
                : GenericTypeArguments;

        public TypeInfo? NotNullable => Nullable.GetUnderlyingType(Type).Info();

        public string Name
        {
            get
            {
                // If we find one, it's likely at the end of the string.
                var split = Type.Name.LastIndexOf('`');
                return split > 0
                    ? Type.Name[..split]
                    : Type.Name;
            }
        }

        public string Namespace => Type.Namespace ?? string.Empty;

        [Pure]
        [ExcludeFromCodeCoverage/* Justification = Debugger experience only. */]
        public override string ToString() => Type.ToCSharpString();

        [Pure]
        public static TypeInfo New(Type type) => new(type, type.GetGenericArguments());
    }
}
