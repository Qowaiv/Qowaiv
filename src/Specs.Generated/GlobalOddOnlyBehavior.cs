#pragma warning disable S3903 // Types should be defined in named namespaces
// The behavior of GlobalOddOnlyId, also without a namespace present

public sealed class GlobalOddOnlyBehavior : Int64IdBehavior
{
    public override bool TryTransform(long value, out long transformed)
        => base.TryTransform(value, out transformed) && value % 2 != 0;
}
