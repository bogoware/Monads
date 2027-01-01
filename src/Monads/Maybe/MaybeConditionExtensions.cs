namespace Bogoware.Monads;

/// <summary>
/// Operations that lift an ordinary value, or the first one of a sequence, to a <see cref="Maybe{T}"/>.
/// </summary>
public static class MaybeConditionExtensions
{
    /// <summary>
    /// Returns <c>Some</c> if the value is not <c>null</c> and satisfies the predicate, otherwise <c>None</c>.
    /// </summary>
    public static Maybe<TValue> SomeIf<TValue>(this TValue? value, Func<TValue, bool> predicate) where TValue : class
        => value is not null && predicate(value) ? new(value) : Maybe<TValue>.None;

    /// <inheritdoc cref="SomeIf{TValue}(TValue,Func{TValue,bool})"/>
    public static Maybe<TValue> SomeIf<TValue>(this TValue? value, Func<TValue, bool> predicate) where TValue : struct
        => value.HasValue && predicate(value.Value) ? new(value.Value) : Maybe<TValue>.None;

    /// <summary>
    /// Returns <c>Some</c> if the value is not <c>null</c> and does not satisfy the predicate, otherwise <c>None</c>.
    /// </summary>
    public static Maybe<TValue> SomeUnless<TValue>(this TValue? value, Func<TValue, bool> predicate) where TValue : class
        => value is not null && !predicate(value) ? new(value) : Maybe<TValue>.None;

    /// <inheritdoc cref="SomeUnless{TValue}(TValue,Func{TValue,bool})"/>
    public static Maybe<TValue> SomeUnless<TValue>(this TValue? value, Func<TValue, bool> predicate) where TValue : struct
        => value.HasValue && !predicate(value.Value) ? new(value.Value) : Maybe<TValue>.None;

    /// <summary>
    /// Returns the first value of the sequence, <c>None</c> if the sequence is <c>null</c> or empty or starts with
    /// <c>null</c>. The sequence is read once and no further than its first value.
    /// </summary>
    public static Maybe<TValue> ToMaybe<TValue>(this IEnumerable<TValue?>? values)
    {
        if (values is null) return Maybe<TValue>.None;
        foreach (var value in values) return new(value);
        return Maybe<TValue>.None;
    }

    /// <inheritdoc cref="ToMaybe{TValue}(IEnumerable{TValue})"/>
    public static Maybe<TValue> ToMaybe<TValue>(this IEnumerable<TValue?>? values) where TValue : struct
    {
        if (values is null) return Maybe<TValue>.None;
        foreach (var value in values) return Maybe.From(value);
        return Maybe<TValue>.None;
    }
}
