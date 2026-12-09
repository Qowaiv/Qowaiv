#pragma warning disable SA1118 // Parameter should not span multiple lines.
#pragma warning disable S4055 // Literals should not be passed as localized parameters

using static Qowaiv.CodeAnalysis.Tag;

namespace Qowaiv.CodeAnalysis;

public static partial class Rule
{
    public static DescriptorContainer UseTestableTimeProvider => New(
        id: 0001,
        title: "Use a testable Time Provider",
        message: "Use a testable (date) time provider instead.",
        description:
            "For testability, the behavior of time providers should " +
            "be adjustable under test. DateTime.Now, DateTime.UtcNow, " +
            "and DateTime.Today lack this possibility.",
        category: Category.Testabilty,
        tags: [Test],
        analyzeTestCode: true);

    public static DescriptorContainer ParseShouldNotFail => New(
        id: 0002,
        title: "Parse should not fail",
        message: "{0}",
        description:
            "Parsing string literals should not fail, as it will crash at runtime.",
        category: Category.RuntimeError,
        severity: DiagnosticSeverity.Error,
        tags: [Error],
        analyzeTestCode: true);

    public static DescriptorContainer DecoratePureFunctions => New(
        id: 0003,
        title: "Decorate pure functions",
        message: "Decorate this method with a [Pure] or [Impure] attribute.",
        description:
            "To help the compiler and code analyzers determine the proper usage " +
            "of pure functions.",
        category: Category.Design,
        tags: ["Diagnostics", "Contracts", "Pure function"],
        isEnabled: false,
        analyzeTestCode: false);

    public static DescriptorContainer TrojanCharactersAreNotAllowed => New(
        id: 0004,
        title: "Characters with Trojan Horse potential are not allowed",
        message: "Trojan Horse character U+{0:X} detected.",
        description:
            "When characters with Trojan Horse potential are found, they should be blocked " +
            "to avoid security risks to the application.",
        category: Category.Security,
        tags: ["Trojan", "Unicode"],
        analyzeTestCode: true);

    public static DescriptorContainer SealClasses => New(
        id: 0005,
        title: "Seal concrete classes unless designed for inheritance",
        message: "Seal this {0} or make it explicitly inheritable.",
        description:
            "Inheritance is one of the pillars of Object Oriented Programming. " +
            "Designing a class to support inheritance however, is hard. As a " +
            "consequence, it is considered a bad practice to unintentionally " +
            "allowing a class to be inheritable.",
        category: Category.Design,
        tags: [Design],
        analyzeTestCode: false);

    public static DescriptorContainer OnlyUnsealedConcreteClassesCanBeInheritable => New(
        id: 0006,
        title: "Only unsealed concrete classes should be decorated as inheritable",
        message: "Remove the [{0}] attribute.",
        description:
            "The inheritable attribute is only meant to be used on concrete classes.",
        category: Category.Design,
        tags: [Design],
        analyzeTestCode: false);

    public static DescriptorContainer UseFileScopedNamespaceDeclarations => New(
        id: 0007,
        title: "Use file-scoped namespace declarations",
        message: "Use a file-scoped namespace declaration instead.",
        description:
            "It reduces the number of braces in a file, and also eliminates the " +
            "wasted horizontal space to the left of the class definition, since " +
            "it no longer needs to be indented.",
        category: Category.Design,
        tags: [Design],
        analyzeTestCode: true);

    public static DescriptorContainer DefinePropertiesAsNotNullable => New(
        id: 0008,
        title: "Define properties as not-nullable for types with a defined empty state",
        message: "Define the property as not-nullable as its type has a defined empty state.",
        description:
            "Value types with an empty state do not benefit from adding nullability " +
            "to it, because the nullable that has a value can still represent an " +
            "empty state.",
        category: Category.Design,
        tags: [Design, .. SVO],
        analyzeTestCode: false);

    public static DescriptorContainer DefineEnumPropertiesAsNotNullable => New(
        id: 0009,
        title: "Define properties as not-nullable for enums with a defined none/empty value",
        message: "Define the property as not-nullable as its type has a defined none/empty value.",
        description:
            "Enums with a none value do not benefit from adding nullability " +
            "to it, because the nullable that has a value can still represent an " +
            "none/empty state.",
        category: Category.Design,
        tags: [Design, "Enum", "Enumeration"],
        analyzeTestCode: false);

    public static DescriptorContainer UseSystemDateOnly => New(
        id: 0010,
        title: "Use System.DateOnly instead of Qowaiv.Date",
        message: "Use DateOnly instead of Date.",
        description:
            "The purpose of `Qowaiv.Date` is to provide a date (only) alternative to DateTime. " +
            "Since .NET 6.0, Microsoft provides DateOnly.",
        category: Category.Design,
        tags: [Design, .. SVO],
        analyzeTestCode: false);

    public static DescriptorContainer DefinePropertiesAsImmutables => New(
        id: 0011,
        title: "Define properties as immutables",
        message: "Remove this setter, make this property init-only, or decorate the type with the mutable attribute.",
        description:
            "Immutable types (classes, interfaces, records, structs) have multiple advantages. " +
            "To benefit from this, all properties should be defined as immutable.",
        category: Category.Design,
        tags: [Design, "Immutability"],
        analyzeTestCode: false);

    public static DescriptorContainer UseImmutableTypesForProperties => New(
        id: 0012,
        title: "Use immutable types for properties",
        message: "Use an immutable type, or decorate the type with the mutable attribute.",
        description:
            "Immutable types (classes, interfaces, records, structs) have multiple advantages. " +
            "To benefit from this, the type of properties should be immutable.",
        category: Category.Design,
        tags: [Design, "Immutability"],
        analyzeTestCode: false);

    public static DescriptorContainer UseQowaivDecimalRounding => New(
        id: 0013,
        title: "Use Qowaiv decimal rounding",
        message: "Use Qowaiv decimal rounding.",
        description:
            "Both the extended functionality and the extension method are reasons to adopt Qowaiv decimal rounding.",
        category: Category.Design,
        tags: [Design, "Readability"],
        analyzeTestCode: true);

    public static DescriptorContainer DefineGlobalUsingStatementsSeparately => New(
        id: 0014,
        title: "Define global using statements separately",
        message: "Define global using statement in a separate file.",
        description:
            "For design and maintainability reasons, it is key that all global usings statements are grouped.",
        category: Category.Design,
        tags: [Design, "Maintainability"],
        analyzeTestCode: true);

    public static DescriptorContainer DefineGlobalUsingStatementsInSingleFile => New(
        id: 0015,
        title: "Define global using statements in single file",
        message: "Define global using statements in '{0}' only.",
        description:
            "For design and maintainability reasons, it is key that all global usings statements are grouped.",
        category: Category.Design,
        tags: [Design, "Maintainability"],
        analyzeTestCode: true);

    public static DescriptorContainer PreferRegularOverPositionalProperties => New(
        id: 0016,
        title: "Prefer regular over positional properties",
        message: "Define {0} as {1}.",
        description:
            "The usage of positional properties, defined in a primary constructor, " +
            "turns out to be cumbersome for public APIs. Therefor the use of " +
            "regular properties is preferred in those cases.",
        category: Category.Design,
        tags: [Design, "Maintainability"],
        analyzeTestCode: false);

    public static DescriptorContainer ApplyArithmeticOperationsOnNonNullablesOnly => New(
        id: 0017,
        title: "Apply arithmetic operations on non-nullables only",
        message: "{0} is potentially null.",
        description:
            ".NET allows arithmetic operations between nullable value types. The " +
            "outcome will be null if any of the arguments turns out to be null, " +
            "which can be confusing or a bug.",
        category: Category.Bug,
        tags: ["nullability", "arithmetic"],
        analyzeTestCode: true);

    public static DescriptorContainer UseQowaivClockTimeProvider => New(
        id: 0018,
        title: "Use Qowaiv.Clock.TimeProvider",
        message: "Use Qowaiv.Clock.TimeProvider",
        description:
            "The purpose of `Qowaiv.Time` is to provide a time (only) alternative to DateTime. " +
            "Since .NET 6.0, Microsoft provides TimeOnly.",
        category: Category.Design,
        tags: [Design],
        analyzeTestCode: true);

    public static DescriptorContainer PreferXmlLinq => New(
        id: 0019,
        title: "Prefer XML to LINQ over DOM",
        message: "Use {0} instead of {1}",
        description:
            "With the introduction of LINQ (2008) Microsoft provided a new way " +
            "of creating XML, using XDocument/XElement. Defacto, the use of " +
            "XmlDocument/XmlElement has become obsolete since then.",
        category: Category.Design,
        tags: ["Performance", "Clarity", "Obsolete"],
        analyzeTestCode: true);

    public static DescriptorContainer UseSystemTextJson => New(
        id: 0020,
        title: "Prefer System.Text.Json over Newtonsoft.Json",
        message: "Use System.Text.Json for JSON serialization",
        description:
            "Use System.Text.Json for JSON serialization as it is both faster, " +
            "with a smaller memory footprint, and built-in in the .NET framework.",
        category: Category.Design,
        tags: ["Performance", "Clarity", "Obsolete"],
        analyzeTestCode: true);

    public static DescriptorContainer UseLeadingZerosToDefineDateConstants => New(
        id: 0021,
        title: "Use leading zeros to define date constants",
        message: "Add {0} leading zero{1} to {2}",
        description:
            "Date constants should comply to ISO 8601 to improve readability.",
        category: Category.Design,
        tags: ["Clarity"],
        analyzeTestCode: true);

    public static DescriptorContainer GuidLiteralsMustBeCompliant => New(
        id: 0022,
        title: "Use compliant GUID literals",
        message: "\"{0}\" does not represent a GUID",
        description: "Non-compliant GUID literals will lead to runtime errors.",
        category: Category.Bug,
        tags: [Bug],
        severity: DiagnosticSeverity.Error,
        analyzeTestCode: true);

    public static DescriptorContainer GuidLiteralsShouldBeProvided => New(
        id: 0023,
        title: "Provide GUID values",
        message: "Provide a GUID value",
        description: "Non-compliant GUID literals will lead to runtime errors.",
        category: Category.Bug,
        tags: [Bug],
        analyzeTestCode: true);

    public static DescriptorContainer UseGuidParseOrEmpty => New(
        id: 0024,
        title: "Create GUID's using Guid.Parse or Guid.Empty",
        message: "Use Guid.Parse() or Guid.Empty instead",
        description: "Non-compliant GUID literals will lead to runtime errors.",
        category: Category.Bug,
        tags: [Bug],
        analyzeTestCode: true);

    public static DescriptorContainer UuidLiteralsMustBeCompliant => New(
        id: 0025,
        title: "Use compliant UUID literals",
        message: "\"{0}\" does not represent a UUID",
        description: "Non-compliant UUID literals will lead to runtime errors.",
        category: Category.Bug,
        tags: [Bug],
        severity: DiagnosticSeverity.Error,
        analyzeTestCode: true);

    public static DescriptorContainer UuidLiteralsShouldBeProvided => New(
        id: 0026,
        title: "Provide UUID values",
        message: "Provide a UUID value",
        description: "Non-compliant UUID literals will lead to runtime errors.",
        category: Category.Bug,
        tags: [Bug],
        analyzeTestCode: true);

    public static DescriptorContainer UseUuidParseOrEmpty => New(
        id: 0027,
        title: "Create UUID's using Uuid.Parse or Uuid.Empty",
        message: "Use Uuid.Parse() or Uuid.Empty instead",
        description: "Non-compliant UUID literals will lead to runtime errors.",
        category: Category.Bug,
        tags: [Bug],
        analyzeTestCode: true);

    public static DescriptorContainer PreferStronglyTypedIdOverGuid => New(
        id: 0028,
        title: "Prefer strongly typed identifiers over GUID",
        message: "Use a strongly typed identifier instead",
        description:
            "To reduce primitive obsession, use strongly typed identifiers " +
            "instead of GUID/UUID's.",
        category: Category.Design,
        tags: [PrimitiveObsession, "GUID", "UUID", "strongly typed", "ID", "identifier"],
        analyzeTestCode: false);

    public static DescriptorContainer PreferStronglyTypedIdOverPrimitives => New(
       id: 0029,
       title: "Prefer strongly typed identifiers over primitives",
       message: "Use a strongly typed identifier instead",
       description:
           "To reduce primitive obsession, use strongly typed identifiers " +
           "instead of primitives such as int's and string's.",
       category: Category.Design,
       tags: [PrimitiveObsession, "string", "int", "long", "strongly typed", "ID", "identifier"],
       analyzeTestCode: false);

    public static DescriptorContainer PreferSVOsOverDataAnnotations => New(
       id: 0030,
       title: "Prefer single value objects over data annotations",
       message: "Use {0} instead",
       description:
           "To reduce primitive obsession, use single value objects " +
           "instead of data annotations.",
       category: Category.Design,
       tags: [PrimitiveObsession, .. SVO, "data annotations"],
       analyzeTestCode: false);

     public static DescriptorContainer UseFormattedAmountLiterals => New(
        id: 0031,
        title: "Use formatted amount literals",
        message: "Format this amount by using group separators",
        description:
            "Numeric literals used with `Qowaiv.Financial.Amount` should use formatting for " +
            "improved readability. This includes proper thousand separators and decimal places.",
        category: Category.Design,
        tags: ["Clarity"],
        analyzeTestCode: true);

    public static DescriptorContainer RoundDoubleAfterConversionToDecimal => New(
        id: 0032,
        title: "Round converted double values",
        message: "Round this converted result",
        description:
            "In .NET 11.0, the conversion from double to decimal is correctly " +
            "rounded instead of being truncated to 15 significant digits. " +
            "Values like 1.23 now convert to 1.229999999999999982236431606. " +
            "This changed behavior should be evaluated case by case.",
        category: Category.Bug,
        tags: ["Bug"],
        analyzeTestCode: true);

    public static DescriptorContainer DefineOnlyOneRequiredAttribute => New(
        id: 0100,
        title: "Define only one Required attribute",
        message: "{0} should not be decorated with more than one required attribute",
        description:
            "The compiler cannot enforce single usages for overridden implementations " +
            "of the [Required] attribute, but would otherwise disallow it.",
        category: Category.Bug,
        tags: [DataAnnotations, "AttributeUsage", Validation, "RequiredAttribute"],
        analyzeTestCode: true);

    public static DescriptorContainer RequiredCannotInvalidateValueTypes => New(
        id: 0101,
        title: "Required attribute cannot invalidate value types",
        message: "The value of this value type will always meet the Required constraints",
        description:
            "The implementation of the Required attribute is to check if the " +
            "value is not null. This is always true for non-nullable value types.",
        category: Category.Bug,
        tags: [DataAnnotations, Validation, "RequiredAttribute"],
        analyzeTestCode: true);

    public static DescriptorContainer UseCompliantValdationAttribute => New(
        id: 0102,
        title: "Use compliant validation attributes",
        message: "The attribute cannot validate this type",
        description:
            "Validation attributes are designed to validate certain member types. " +
            "When applied on other types, this is invalid, and might even crash.",
        category: Category.Bug,
        tags: [DataAnnotations, Validation, "ValidationAttribute"],
        analyzeTestCode: true);

    public static DescriptorContainer DecorateValidationAttributes => New(
        id: 0103,
        title: "Decorate validation attributes",
        message: "The attribute lacks a [Validates] attribute",
        description:
           "To ensure that validation attributes are only used on properties " +
            "that can be validated, they should be decorated with the " +
            "[Validates] attribute, so that QW0102 can enforce usage.",
        category: Category.Design,
        tags: [DataAnnotations, Validation, "ValidationAttribute"],
        analyzeTestCode: false);

    public static DescriptorContainer UseValidatesAttributeOnValidationAttributesOnly => New(
        id: 0104,
        title: "Use validates attribute on validation attributes only",
        message: "The [Validates] attribute has no meaning on this type",
        description:
            "The [Validates] attribute only has meaning when defined on a " +
            "validation attribute.",
        category: Category.Bug,
        tags: [DataAnnotations, Validation, "ValidationAttribute"],
        analyzeTestCode: false);

    public static DescriptorContainer UseValidatesAsArrayOnBeneficialMembers => New(
        id: 0105,
        title: "Use [ValidatesAsArray] on beneficial members only",
        message: "Remove [ValidatesAsArray], it has no effect on this member",
        description:
            "The [ValidatesAsArray] attribute is only useful for enumerable " +
            "members: for a non-sealed collection type it avoids " +
            "circular-dependency tracking, and for a member without an " +
            "element type (a non-generic IEnumerable) it resolves the items " +
            "by their runtime type. Arrays, structs, and sealed classes that " +
            "implement IEnumerable<T> are already resolved as a fixed type, " +
            "so the attribute has no effect there.",
        category: Category.Design,
        tags: [DataAnnotations, Validation],
        analyzeTestCode: true);

#pragma warning disable S107 // Methods should not have too many parameters
    // it calls a ctor with even more arguments.
    private static DescriptorContainer New(
        int id,
        string title,
        string message,
        string description,
        string[] tags,
        Category category,
        bool analyzeTestCode,
        DiagnosticSeverity severity = DiagnosticSeverity.Warning,
        bool isEnabled = true)
#pragma warning restore S107 // Methods should not have too many parameters
        => new()
        {
            AnalyzeTestCode = analyzeTestCode,
            Descriptor = new(
                id: $"QW{id:0000}",
                title: title,
                messageFormat: message,
                customTags: tags,
                category: category.DisplayName(),
                defaultSeverity: severity,
                isEnabledByDefault: isEnabled,
                description: description,
                helpLinkUri: $"https://qowaiv.org/rules/QW{id:0000}"),
        };
}
