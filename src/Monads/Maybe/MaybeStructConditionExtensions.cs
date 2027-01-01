namespace Bogoware.Monads;

/// <summary>
/// Conditions on a value type that is not nullable. They cannot be in <see cref="MaybeConditionExtensions"/>,
/// where their signature would differ from that of the reference types by the constraint alone.
/// </summary>
public static class MaybeStructConditionExtensions
{
    extension<TValue>(TValue value) where TValue : struct
    {
        /// <summary>
        /// Returns <c>Some</c> if the value satisfies the predicate, otherwise <c>None</c>.
        /// </summary>
        public Maybe<TValue> SomeIf(Func<TValue, bool> predicate) => predicate(value) ? new(value) : default;

        /// <summary>
        /// Returns <c>Some</c> if the value does not satisfy the predicate, otherwise <c>None</c>.
        /// </summary>
        public Maybe<TValue> SomeUnless(Func<TValue, bool> predicate) => predicate(value) ? default : new(value);
    }
}
