namespace Bogoware.Monads;

/// <summary>
/// Operations that lift an ordinary value, or the first one of a sequence, to a <see cref="Maybe{T}"/>.
/// </summary>
public static class MaybeConditionExtensions
{
    extension<TValue>(TValue? value) where TValue : class
    {
        /// <summary>
        /// Returns <c>Some</c> if the value is not <c>null</c> and satisfies the predicate, otherwise <c>None</c>.
        /// </summary>
        public Maybe<TValue> SomeIf(Func<TValue, bool> predicate)
            => value is not null && predicate(value) ? new(value) : default;

        /// <summary>
        /// Returns <c>Some</c> if the value is not <c>null</c> and does not satisfy the predicate, otherwise <c>None</c>.
        /// </summary>
        public Maybe<TValue> SomeUnless(Func<TValue, bool> predicate)
            => value is not null && !predicate(value) ? new(value) : default;
    }

    extension<TValue>(TValue? value) where TValue : struct
    {
        /// <summary>
        /// Returns <c>Some</c> if the value is not <c>null</c> and satisfies the predicate, otherwise <c>None</c>.
        /// </summary>
        public Maybe<TValue> SomeIf(Func<TValue, bool> predicate)
            => value is { } present && predicate(present) ? new(present) : default;

        /// <summary>
        /// Returns <c>Some</c> if the value is not <c>null</c> and does not satisfy the predicate, otherwise <c>None</c>.
        /// </summary>
        public Maybe<TValue> SomeUnless(Func<TValue, bool> predicate)
            => value is { } present && !predicate(present) ? new(present) : default;
    }

    extension<TValue>(IEnumerable<TValue?>? values)
    {
        /// <summary>
        /// Returns the first value of the sequence, <c>None</c> if the sequence is <c>null</c> or empty or starts with
        /// <c>null</c>. The sequence is read once and no further than its first value.
        /// </summary>
        public Maybe<TValue> FirstOrNone()
        {
            if (values is null) return default;
            foreach (var value in values) return new(value);
            return default;
        }
    }

    extension<TValue>(IEnumerable<TValue?>? values) where TValue : struct
    {
        /// <summary>
        /// Returns the first value of the sequence, <c>None</c> if the sequence is <c>null</c> or empty or starts with
        /// <c>null</c>. The sequence is read once and no further than its first value.
        /// </summary>
        public Maybe<TValue> FirstOrNone()
        {
            if (values is null) return default;
            foreach (var value in values) return Maybe.From(value);
            return default;
        }
    }
}
