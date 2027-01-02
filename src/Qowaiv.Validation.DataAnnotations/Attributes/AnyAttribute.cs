using System.Collections.Enumerable;

namespace Qowaiv.Validation.DataAnnotations;

/// <summary>Specifies that a field should at least have one item in its collection.</summary>
[AttributeUsage(AttributeTarget.Member, AllowMultiple = false)]
[Validates(typeof(IEnumerable))]
public class AnyAttribute : RequiredAttribute
{
    /// <summary>Initializes a new instance of the <see cref="AnyAttribute"/> class.</summary>
    public AnyAttribute()
    {
        ErrorMessageResourceType = typeof(QowaivValidationMessages);
        ErrorMessageResourceName = nameof(QowaivValidationMessages.MandatoryAttribute_ValidationError);
    }

    /// <summary>Returns <see langword="true" /> if the value is not <see langword="null" /> and the collection
    /// has any item, otherwise <see langword="false" />.
    /// </summary>
    [Pure]
    public override bool IsValid(object? value) => this.PostValidate(value switch
    {
        null => false,
        ICollection collection => collection.Count > 0,
        string str => str.Length > 0,
        IEnumerable enumerable => enumerable.Any(),
        _ => true,
    });
}
