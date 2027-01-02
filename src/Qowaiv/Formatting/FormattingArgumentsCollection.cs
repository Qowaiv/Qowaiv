namespace Qowaiv.Formatting;

/// <summary>Represents a collection of formatting arguments.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class FormattingArgumentsCollection : IEnumerable<KeyValuePair<Type, FormattingArguments>>
{
    /// <summary>Initializes a new instance of the <see cref="FormattingArgumentsCollection" /> class based on the current culture.</summary>
    public FormattingArgumentsCollection() : this(formatProvider: null) { }

    /// <summary>Initializes a new instance of the <see cref="FormattingArgumentsCollection" /> class based on the specified format provider.</summary>
    /// <param name="formatProvider">
    /// The default format provider.
    /// </param>
    public FormattingArgumentsCollection(IFormatProvider? formatProvider) : this(formatProvider, parent: null) { }

    /// <summary>Initializes a new instance of the <see cref="FormattingArgumentsCollection" /> class based on the specified format provider.</summary>
    /// <param name="formatProvider">
    /// The default format provider.
    /// </param>
    /// <param name="parent">
    /// the optional parent collection to inherit item from.
    /// </param>
    public FormattingArgumentsCollection(IFormatProvider? formatProvider, FormattingArgumentsCollection? parent)
    {
        FormatProvider = formatProvider ?? CultureInfo.CurrentCulture;

        if (parent is not null)
        {
            foreach (var kvp in parent.dict)
            {
                dict[kvp.Key] = kvp.Value;
            }
        }
    }

    /// <summary>The underlying dictionary.</summary>
    private readonly Dictionary<Type, FormattingArguments> dict = [];

    /// <summary>Gets the default format provider of the collection.</summary>
    public IFormatProvider FormatProvider { get; }

    /// <summary>Formats the object using the formatting arguments from the collection.</summary>
    /// <param name="obj">
    /// The IFormattable object to get the formatted string representation from.
    /// </param>
    /// <returns>
    /// A formatted string representing the object.
    /// </returns>
    [Pure]
    public string? ToString(IFormattable? obj) => Get(obj?.GetType()).ToString(obj);

    /// <summary>Formats the object using the formatting arguments of the collection.</summary>
    /// <param name="obj">
    /// The object to get the formatted string representation from.
    /// </param>
    /// <returns>
    /// A formatted string representing the object.
    /// </returns>
    /// <remarks>
    /// If the object does not implement IFormattable, the ToString() will be used.
    /// </remarks>
    [Pure]
    [return: NotNullIfNotNull(nameof(obj))]
    public string? ToString(object? obj)
        => obj is IFormattable formattable
            ? ToString(formattable)
            : obj?.ToString();

    /// <summary>Replaces the format item in a specified string with the string representation
    /// of a corresponding object in a specified array.
    /// </summary>
    /// <param name="format">
    /// A composite format string.
    /// </param>
    /// <param name="args">
    /// An object array that contains zero or more objects to format.
    /// </param>
    /// <returns>
    /// A copy of format in which the format items have been replaced by the string
    /// representation of the corresponding objects in args.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// format or args is <see langword="null" />.
    /// </exception>
    /// <exception cref="FormatException">
    /// format is invalid.-or- The index of a format item is less than zero, or greater
    /// than or equal to the length of the args array.
    /// </exception>
    /// <remarks>
    /// This implementation is a (tweaked) copy of the implementation of <see cref="string" />.Format().
    /// </remarks>
    [Pure]
#nullable disable
#pragma warning disable S125 // Sections of code should not be "commented out"
#pragma warning disable S134 // Control flow statements "if", "switch", "for", "foreach", "while", "do"  and "try" should not be nested too deeply
#pragma warning disable S138 // Functions should not have too many lines of code
#pragma warning disable S1227 // break statements should not be used except for switch cases
#pragma warning disable S1541 // Methods and properties should not be too complex
#pragma warning disable S1854 // Dead stores should be removed
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
#pragma warning disable IDE0045 // Simplify if
#pragma warning disable IDE0046 // Simplify if
#pragma warning disable IDE0059 // Unnecessary assignment of a value

    // This code is here as reference, so we don't want to touch it.
    public string Format(string format, params object[] args)
    {
        Guard.NotNull(format);
        Guard.NotNull(args);

        var sb = new StringBuilder();
        int pos = 0;
        int len = format.Length;
        char ch = '\x0';

        var provider = FormatProvider;

        // This is different form string.Format, as the provider is never null.
        ICustomFormatter cf = provider.GetFormat<ICustomFormatter>();

        while (true)
        {
            int p = pos;
            int i = pos;
            while (pos < len)
            {
                ch = format[pos];

                pos++;
                if (ch == '}')
                {
                    if (pos < len && format[pos] == '}') // Treat as escape character for }}
                        pos++;
                    else
                        FormatError();
                }

                if (ch == '{')
                {
                    if (pos < len && format[pos] == '{') // Treat as escape character for {{
                        pos++;
                    else
                    {
                        pos--;
                        break;
                    }
                }

                sb.Append(ch);
            }

            if (pos == len) break;

            pos++;
            if (pos == len || (ch = format[pos]) < '0' || ch > '9') FormatError();
            int index = 0;
            do
            {
                index = (index * 10) + ch - '0';
                pos++;
                if (pos == len) FormatError();
                ch = format[pos];
            }
            while (ch >= '0' && ch <= '9' && index < 1000000);

            if (index >= args.Length) { FormatErrorIndexOutOfRange(); }

            while (pos < len && (ch = format[pos]) == ' ') pos++;
            bool leftJustify = false;
            int width = 0;
            if (ch == ',')
            {
                pos++;
                while (pos < len && format[pos] == ' ') pos++;

                if (pos == len) FormatError();
                ch = format[pos];
                if (ch == '-')
                {
                    leftJustify = true;
                    pos++;
                    if (pos == len) FormatError();
                    ch = format[pos];
                }
                if (ch is < '0' or > '9') FormatError();
                do
                {
                    width = (width * 10) + ch - '0';
                    pos++;
                    if (pos == len) FormatError();
                    ch = format[pos];
                }
                while (ch >= '0' && ch <= '9' && width < 1000000);
            }

            while (pos < len && (ch = format[pos]) == ' ') pos++;
            object arg = args[index];
            StringBuilder fmt = null;
            if (ch == ':')
            {
                pos++;
                p = pos;
                i = pos;
                while (true)
                {
                    if (pos == len) FormatError();
                    ch = format[pos];
                    pos++;
                    if (ch == '{')
                    {
                        if (pos < len && format[pos] == '{') // Treat as escape character for {{
                            pos++;
                        else
                            FormatError();
                    }
                    else if (ch == '}')
                    {
                        if (pos < len && format[pos] == '}') // Treat as escape character for }}
                            pos++;
                        else
                        {
                            pos--;
                            break;
                        }
                    }

                    fmt ??= new StringBuilder();
                    fmt.Append(ch);
                }
            }
            if (ch != '}') FormatError();
            pos++;
            string sFmt = null;
            string s = null;
            if (cf != null)
            {
                if (fmt != null)
                {
                    sFmt = fmt.ToString();
                }
                s = cf.Format(sFmt, arg, provider);
            }

            if (s == null)
            {
                if (arg is IFormattable formattableArg)
                {
                    if (sFmt == null && fmt != null)
                    {
                        sFmt = fmt.ToString();
                    }

                    // This is different from string.Format.
                    // If no format is specified, search for a preferred format in the collection.
                    if (string.IsNullOrEmpty(sFmt))
                    {
                        s = ToString(formattableArg);
                    }
                    else
                    {
                        s = formattableArg.ToString(sFmt, provider);
                    }
                }
                else if (arg != null)
                {
                    s = arg.ToString();
                }
            }

            s ??= string.Empty;
            int pad = width - s.Length;
            if (!leftJustify && pad > 0) sb.Append(' ', pad);
            sb.Append(s);
            if (leftJustify && pad > 0) sb.Append(' ', pad);
        }
        return sb.ToString();
    }
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
#pragma warning restore S1854 // Dead stores should be removed
#pragma warning restore S1541 // Methods and properties should not be too complex
#pragma warning restore S1227 // break statements should not be used except for switch cases
#pragma warning restore S138 // Functions should not have too many lines of code
#pragma warning restore S134 // Control flow statements "if", "switch", "for", "foreach", "while", "do"  and "try" should not be nested too deeply
#pragma warning restore S125 // Sections of code should not be "commented out"
#pragma warning restore IDE0059 // Unnecessary assignment of a value
#nullable enable

    private static void FormatError() => throw new FormatException(QowaivMessages.FormatException_InvalidFormat);

    private static void FormatErrorIndexOutOfRange() => throw new FormatException(QowaivMessages.FormatException_IndexOutOfRange);

    /// <summary>Adds a format for the specified type.</summary>
    /// <param name="type">
    /// The type to specify a format for.
    /// </param>
    /// <param name="format">
    /// The format.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// The type is <see langword="null" />.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The type represents a type not implementing System.IFormattable.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// An element with the same type already exists in the collection.
    /// </exception>
    public void Add(Type type, string format) => Add(type, new FormattingArguments(format));

    /// <summary>Adds a format provider for the specified type.</summary>
    /// <param name="type">
    /// The type to specify a format for.
    /// </param>
    /// <param name="formatProvider">
    /// The format provider.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// The type is <see langword="null" />.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The type represents a type not implementing System.IFormattable.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// An element with the same type already exists in the collection.
    /// </exception>
    public void Add(Type type, IFormatProvider formatProvider) => Add(type, new FormattingArguments(formatProvider));

    /// <summary>Adds a format and format provider for the specified type.</summary>
    /// <param name="type">
    /// The type to specify a format for.
    /// </param>
    /// <param name="format">
    /// The format.
    /// </param>
    /// <param name="formatProvider">
    /// The format provider.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// The type is <see langword="null" />.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The type represents a type not implementing System.IFormattable.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// An element with the same type already exists in the collection.
    /// </exception>
    public void Add(Type type, string format, IFormatProvider formatProvider) => Add(type, new FormattingArguments(format, formatProvider));

    /// <summary>Adds a format and format provider for the specified type.</summary>
    /// <param name="type">
    /// The type to specify a format for.
    /// </param>
    /// <param name="arguments">
    /// The formatting arguments.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// The type is <see langword="null" />.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The type represents a type not implementing System.IFormattable.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// An element with the same type already exists in the collection.
    /// </exception>
    public void Add(Type type, FormattingArguments arguments)
    {
        Guard.ImplementsIFormattable(type);
        dict.Add(type, arguments);
    }

    /// <summary>Sets a format for the specified type.</summary>
    /// <param name="type">
    /// The type to specify a format for.
    /// </param>
    /// <param name="format">
    /// The format.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// The type is <see langword="null" />.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The type represents a type not implementing System.IFormattable.
    /// </exception>
    public void Set(Type type, string format) => Set(type, new FormattingArguments(format));

    /// <summary>Sets a format provider for the specified type.</summary>
    /// <param name="type">
    /// The type to specify a format for.
    /// </param>
    /// <param name="formatProvider">
    /// The format provider.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// The type is <see langword="null" />.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The type represents a type not implementing System.IFormattable.
    /// </exception>
    public void Set(Type type, IFormatProvider formatProvider) => Set(type, new FormattingArguments(formatProvider));

    /// <summary>Sets a format and format provider for the specified type.</summary>
    /// <param name="type">
    /// The type to specify a format for.
    /// </param>
    /// <param name="format">
    /// The format.
    /// </param>
    /// <param name="formatProvider">
    /// The format provider.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// The type is <see langword="null" />.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The type represents a type not implementing System.IFormattable.
    /// </exception>
    public void Set(Type type, string format, IFormatProvider formatProvider) => Set(type, new FormattingArguments(format, formatProvider));

    /// <summary>Sets a format and format provider for the specified type.</summary>
    /// <param name="type">
    /// The type to specify a format for.
    /// </param>
    /// <param name="arguments">
    /// The formatting arguments.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// The type is <see langword="null" />.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The type represents a type not implementing System.IFormattable.
    /// </exception>
    public void Set(Type type, FormattingArguments arguments)
    {
        Guard.ImplementsIFormattable(type);
        dict[type] = arguments;
    }

    /// <summary>Returns <see langword="true" /> if the collection contains the type, otherwise <see langword="false" />.</summary>
    /// <param name="type">
    /// The type to test for.
    /// </param>
    [Pure]
    public bool Contains(Type type) => dict.ContainsKey(type);

    /// <summary>Removes the formatting arguments for the specified type.</summary>
    /// <param name="type">
    /// The type to remove from the collection.
    /// </param>
    /// <returns>
    /// <see langword="true" /> if type was removed, otherwise <see langword="false" />.
    /// </returns>
    [CollectionMutation]
    public bool Remove(Type type) => dict.Remove(type);

    /// <summary>Gets the formatting arguments for the specified type.</summary>
    /// <param name="type">
    /// The type to get the format for.
    /// </param>
    /// <returns>
    /// Returns formatting arguments.
    /// </returns>
    /// <remarks>
    /// If no specific formatting arguments are specified for the type, the
    /// default formatting arguments are returned.
    /// </remarks>
    [Pure]
    public FormattingArguments Get(Type? type)
    {
        string? format = null;
        IFormatProvider? formatProvider = null;

        if (type is not null && dict.TryGetValue(type, out var arguments))
        {
            format = arguments.Format;
            formatProvider = arguments.FormatProvider;
        }
        return new(format, formatProvider ?? FormatProvider);
    }

    /// <summary>Gets a collection containing the types for the collection.</summary>
    public IReadOnlyCollection<Type> Types => dict.Keys;

    /// <summary>Returns an enumerator that iterates through the collection.</summary>
    [Pure]
    IEnumerator<KeyValuePair<Type, FormattingArguments>> IEnumerable<KeyValuePair<Type, FormattingArguments>>.GetEnumerator() => GetEnumerator();

    /// <summary>Returns an enumerator that iterates through the collection.</summary>
    [Pure]
    [ExcludeFromCodeCoverage/* Justification = "Legacy non-generic interface." */]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Returns an enumerator that iterates through the collection.</summary>
    /// <remarks>
    /// this is used by IEnumerable.GetObjectData() so that it can be
    /// changed by derived classes.
    /// </remarks>
    [Pure]
    protected virtual IEnumerator<KeyValuePair<Type, FormattingArguments>> GetEnumerator() => dict.GetEnumerator();

    /// <summary>Clears all formatting arguments in the collection.</summary>
    public void Clear() => dict.Clear();

    /// <summary>Gets the number of formatting arguments in the collection.</summary>
    public int Count => dict.Count;

    /// <summary>Returns a <see cref="string" /> that represents the current formatting arguments collection for debug purposes.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay
        => string.Format(
            CultureInfo.InvariantCulture,
            "FormattingArgumentsCollection: '{0}', Items: {1}",
            FormatProvider,
            Count);
}
