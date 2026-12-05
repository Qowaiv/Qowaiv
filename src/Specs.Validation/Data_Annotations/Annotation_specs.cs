using Qowaiv.Validation.DataAnnotations;

namespace Data_annotations.Annotation_specs;

public class Does_not_crash_on
{
    [Test]
    public void inaccessible_property()
        => new AnnotatedModelValidator<Model.With.InaccessibleProperty>()
        .Validate(new())
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value is inaccessible.", "ThrowsOnGet"));

    [Test]
    public void indexed_property()
        => new AnnotatedModelValidator<Model.With.IndexedProperty>()
        .Validate(new())
        .Should().BeValid();

    [Test]
    public void set_only_property()
        => new AnnotatedModelValidator<Model.With.SetOnlyProperty>()
        .Validate(new())
        .Should().BeValid();

    [Test]
    public void non_generic_enumerables()
     => new AnnotatedModelValidator<Model.With.NonGenericEnumerable>()
        .Validate(new() { Items = ["one"] })
        .Should().BeValid();

    [Test]
    public void enumerables_without_count()
     => new AnnotatedModelValidator<Model.With.Enumerables>()
        .Validate(new())
        .Should().BeValid();

    [Test]
    public void IValidatableObject_returning_null()
        => new Model.With.NullValidatable()
        .ValidateAnnotations()
        .Should().BeValid()
        .WithoutMessages();
}

public class Resolves_property
{
    [Test]
    public void validates_attributes()
        => new Model.With.AnnotatedProperty() { Name = "An" }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The length of the Name field should be at least 3.", "Name"));
}

public class Resolves
{
    [Test]
    public void Display_attribute()
        => new Model.With.Display() { Prop = "Too long" }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The length of the Property field should be at most 2.", "Prop"));

    [Test]
    public void inherritable_member()
        => new Model.With.InheritableMember { Member = new Model.Inherited { Value = 17 } }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Member.Value"));

    [Test]
    public void inherritable_member_that_is_validatable()
        => new Model.With.InheritableMember { Member = new Model.ValidatableInherited() }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("Derived is invalid.", "Member"));

    [Test]
    public void validation_context_for_attributes_of_not_sealed_members()
        => new Model.With.Registration { Account = new() { Email = "info@qowaiv.org", Confirmation = "info@qowaiv.com" } }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("'Confirmation' and 'Email' do not match.", "Account.Confirmation"));
}

public class Validates_recursive_models
{
    [Test]
    public void self_referencing_member()
        => new Model.With.SelfReference { Value = 42, Next = new() { Value = 17 } }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Next.Value"));

    [Test]
    public void deeply_nested_self_references()
        => new Model.With.SelfReference { Value = 42, Next = new() { Value = 42, Next = new() { Value = 17 } } }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Next.Next.Value"));

    [Test]
    public void self_referencing_array_member()
        => new Model.With.Folder { Value = 42, SubFolders = [new() { Value = 17 }] }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "SubFolders[0].Value"));

    [Test]
    public void terminates_on_instance_cycles()
    {
        var model = new Model.With.SelfReference { Value = 17 };
        model.Next = model;

        model.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Value"));
    }

    [Test]
    public void mutually_referencing_members()
        => new Model.With.MutualA { B = new() { Value = 17 } }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "B.Value"));

    [Test]
    public void sealed_type_in_a_cycle()
        => new Model.With.UnsealedInner { Value = 42, Cycle = new() { Inner = new() { Value = 17 } } }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Cycle.Inner.Value"));
}

public class Validates_sealed_collections
{
    [Test]
    public void that_implement_IValidatableObject()
        => new Model.With.WithLines { Lines = new() }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("At least one line is required.", "Lines"));

    [Test]
    public void that_enumerate_themselves()
    {
        var tree = new Model.With.Tree { Value = 42 };
        tree.Add(new Model.With.Tree { Value = 17 });

        tree.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "[0].Value"));
    }

    [Test]
    public void that_enumerate_each_other()
    {
        var group = new Model.With.Group { Value = 42 };
        var member = new Model.With.GroupMember { Value = 17 };
        group.Add(member);
        member.Add(group);

        group.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "[0].Value"));
    }
}

public class Validates_nullable_structs
{
    [Test]
    public void with_the_path_of_the_member()
        => new Model.With.NullableInner { Inner = new() { Value = 17 } }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Inner.Value"));

    [Test]
    public void that_are_validatable_once()
        => new Model.With.NullableValidatableInner { Inner = new() }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("Inner is invalid.", "Inner"));

    [Test]
    public void without_value_as_valid()
        => new Model.With.NullableInner()
        .ValidateAnnotations()
        .Should().BeValid()
        .WithoutMessages();

    [Test]
    public void as_items_of_a_collection()
        => new Model.With.NullableInners { Items = [new() { Value = 17 }, null] }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Items[0].Value"));

    [Test]
    public void that_refer_back_to_their_owner()
    {
        // Validating the struct first, makes it being annotated before (higher up the call stack) its owner.
        AnnotatedModelValidator.Validate(new Model.With.Engine { Power = 42 })
            .Should().BeValid();

        new Model.With.Car { Engine = new Model.With.Engine { Power = 17 } }
            .ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The value of the Power field is not allowed.", "Engine.Power"));
    }
}

/// <remarks>
/// .NET types lack annotations, and some of them can be walked (nearly) endlessly.
/// </remarks>
public class Does_not_validate_members_of_dotnet_types
{
    [Test]
    public void like_DirectoryInfo()
        => new Model.With.DotNetMembers { Directory = new System.IO.DirectoryInfo(".") }
        .ValidateAnnotations()
        .Should().BeValid()
        .WithoutMessages();

    [Test]
    public void like_FileInfo()
        => new Model.With.DotNetMembers { File = new System.IO.FileInfo("qowaiv.slnx") }
        .ValidateAnnotations()
        .Should().BeValid()
        .WithoutMessages();

    [Test]
    public void like_Type()
        => new Model.With.DotNetMembers { Type = typeof(string) }
        .ValidateAnnotations()
        .Should().BeValid()
        .WithoutMessages();

    [Test]
    public void inherited_by_models()
    {
        // Once thrown, the inherited TargetSite refers to the reflection model.
        Model.With.InvalidModelException exception;
        try { throw new Model.With.InvalidModelException(); }
        catch (Model.With.InvalidModelException thrown) { exception = thrown; }

        exception.ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessage(ValidationMessage.Error("The Code field is required.", "Code"));
    }
}

public class Validates_items_of_dotnet
{
    [Test]
    public void lists()
        => new Model.With.NumberedList { Items = [new() { Number = 42 }, new() { Number = 17 }] }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Number field is not allowed.", "Items[1].Number"));

    [Test]
    public void lists_of_not_sealed_items()
        => new Model.With.InheritableList { Items = [new Model.Inheritable(), new Model.Inherited { Value = 17 }] }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Value field is not allowed.", "Items[1].Value"));

    [Test]
    public void dictionaries()
        => new Model.With.NumberedDictionary { Items = { ["answer"] = new() { Number = 17 } } }
        .ValidateAnnotations()
        .Should().BeInvalid()
        .WithMessage(ValidationMessage.Error("The value of the Number field is not allowed.", "Items[0].Value.Number"));
}

public class Ingores
{
    [Test]
    public void not_annotated_model()
        => new Model.Without.Annotations() { Required = null! }
            .ValidateAnnotations()
            .Should().BeValid()
            .WithoutMessages();

    [Test]
    public void required_attribute_on_value_type()
        => new Model.With.RequiredOnValueType()
            .ValidateAnnotations()
            .Should().BeInvalid()
            .WithMessages(
                ValidationMessage.Error("The Required field is required.", "Required"),
                ValidationMessage.Error("The Mandatory field is required.", "Mandatory"));
}
