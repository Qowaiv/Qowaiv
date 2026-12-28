using Specs;

namespace Diagnostics.Contracts.Impure_attribute_specs;

public class Can_decorate_methods_with
{
    [Test]
    public void Collection_mutation_attribute()
       => typeof(SomeClass).GetMethod(nameof(SomeClass.WithCollectionMutation)).Should().BeDecoratedWith<CollectionMutationAttribute>();

    [Test]
    public void Impure_attribute()
        => typeof(SomeClass).GetMethod(nameof(SomeClass.WithImpure)).Should().BeDecoratedWith<ImpureAttribute>();

    [Test]
    public void Fluent_syntax_attribute()
        => typeof(SomeClass).GetMethod(nameof(SomeClass.WithFluentSyntax)).Should().BeDecoratedWith<FluentSyntaxAttribute>();
}

internal class SomeClass
{
    [CollectionMutation("It just returns if addition worked.")]
    public bool WithCollectionMutation(HashSet<SomeClass> set) => set.Add(this);

    [Impure("It has side effects.")]
    public static int WithImpure() => Rnd.New().Next();

    [FluentSyntax("We like fluent syntaxes.")]
    public SomeClass WithFluentSyntax() => this;
}
