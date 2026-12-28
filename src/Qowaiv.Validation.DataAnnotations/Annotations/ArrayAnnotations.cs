namespace Qowaiv.Validation.DataAnnotations;

internal readonly record struct ArrayAnnotations(TypeAnnotations? Annotations, Type? NotCircular, bool ArrayLike = true);
