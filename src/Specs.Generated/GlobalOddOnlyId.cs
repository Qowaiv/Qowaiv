#pragma warning disable S3903 // Types should be defined in named namespaces
// This type checks if the build of an ID with its own behavior without a namespace present works

[Id<GlobalOddOnlyBehavior, long>]
public readonly partial struct GlobalOddOnlyId { }
