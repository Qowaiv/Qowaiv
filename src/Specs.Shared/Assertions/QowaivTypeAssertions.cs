using AwesomeAssertions.Execution;
using AwesomeAssertions.Primitives;

namespace AwesomeAssertions;

public static class QowaivTypeAssertions
{
    extension(TypeAssertions assertions)
    {
        /// <summary>Asserts that the type converter exists for the specified type.</summary>
        [CustomAssertion]
        public AndConstraint<TypeAssertions> HaveTypeConverterDefined(string because = "", params object[] becauseArgs)
        {
            var converter = TypeDescriptor.GetConverter(assertions.Subject);

            assertions.CurrentAssertionChain
               .BecauseOf(because, becauseArgs)
               .ForCondition(converter.GetType() != typeof(TypeConverter))
               .FailWith($"There is no type converter defined for '{assertions.Subject}'.");

            return new AndConstraint<TypeAssertions>(assertions);
        }

        /// <summary>Asserts that the type converter exists for the specified type.</summary>
        [CustomAssertion]
        public AndConstraint<TypeAssertions> HaveNoTypeConverterDefined(string because = "", params object[] becauseArgs)
        {
            var converter = TypeDescriptor.GetConverter(assertions.Subject);

            assertions.CurrentAssertionChain
               .BecauseOf(because, becauseArgs)
               .ForCondition(converter.GetType() == typeof(TypeConverter))
               .FailWith($"There is a type converter defined for '{assertions.Subject}' ({converter.GetType().FullName}).");

            return new AndConstraint<TypeAssertions>(assertions);
        } 
    }

#if !NETSTANDARD2_0

    extension(DateOnlyAssertions assertions)
    {
        public AndConstraint<DateOnlyAssertions> BeInRange(DateOnly minimumValue, DateOnly maximumValue, string because = "", params object[] becauseArgs)
        {
            assertions.CurrentAssertionChain
                .ForCondition(assertions.Subject >= minimumValue && assertions.Subject <= maximumValue)
                .BecauseOf(because, becauseArgs)
                .FailWith(
                    "Expected {context:object} to be between {0} and {1}{reason}, but found {2}.",
                    minimumValue, maximumValue, assertions.Subject);

            return new AndConstraint<DateOnlyAssertions>(assertions);
        }
    }

#endif
}
