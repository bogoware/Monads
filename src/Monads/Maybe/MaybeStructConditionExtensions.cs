namespace Bogoware.Monads;

/// <summary>
/// Conditions on a value type that is not nullable. They cannot be in <see cref="MaybeConditionExtensions"/>,
/// where their signature would differ from that of the reference types by the constraint alone.
/// </summary>
public static class MaybeStructConditionExtensions
{
    /// <summary>
    /// Returns <c>Some</c> if the value satisfies the predicate, otherwise <c>None</c>.
    /// </summary>
    public static Maybe<TValue> SomeIf<TValue>(this TValue value, Func<TValue, bool> predicate) where TValue : struct
        => predicate(value) ? new(value) : Maybe<TValue>.None;

    /// <summary>
    /// Returns <c>Some</c> if the value does not satisfy the predicate, otherwise <c>None</c>.
    /// </summary>
    public static Maybe<TValue> SomeUnless<TValue>(this TValue value, Func<TValue, bool> predicate) where TValue : struct
        => predicate(value) ? Maybe<TValue>.None : new(value);
}
