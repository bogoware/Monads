namespace Bogoware.Monads;

/// <summary>The operations on a sequence of <see cref="Maybe{T}"/>s.</summary>
public static class MaybeEnumerableExtensions
{
    extension<TValue>(IEnumerable<Maybe<TValue>> maybes)
    {
        /// <summary>Takes the values out, and drops the <c>None</c>s.</summary>
        public IEnumerable<TValue> SelectValues()
            => Enumerable.Where(maybes, maybe => maybe.IsSome).Select(maybe => maybe.SomeValue);

        /// <summary>Maps the values to new ones; <c>null</c> becomes <c>None</c>.</summary>
        public IEnumerable<Maybe<TNewValue>> MapEach<TNewValue>(Func<TValue, TNewValue?> map) => maybes.Select(maybe => maybe.Map(map));

        /// <summary>Maps the values to new ones; <c>null</c> becomes <c>None</c>.</summary>
        public IEnumerable<Maybe<TNewValue>> MapEach<TNewValue>(Func<TValue, TNewValue?> map) where TNewValue : struct
            => maybes.Select(maybe => maybe.Map(map));

        /// <summary>Goes on from each value with the operation that gives another <see cref="Maybe{T}"/>; a <c>None</c> stays so.</summary>
        public IEnumerable<Maybe<TNewValue>> BindEach<TNewValue>(Func<TValue, Maybe<TNewValue>> map)
            => maybes.Select(maybe => maybe.Bind(map));

        /// <summary>Gives the result of the function on each value, or the second argument where there is none.</summary>
        public IEnumerable<TResult> MatchEach<TResult>(Func<TValue, TResult> value, TResult none)
            => maybes.Select(maybe => maybe.Match(value, none));

        /// <summary>Gives the result of the first function on each value, and of the second one where there is none.</summary>
        public IEnumerable<TResult> MatchEach<TResult>(Func<TValue, TResult> value, Func<TResult> none)
            => maybes.Select(maybe => maybe.Match(value, none));

        /// <summary>Keeps the values that satisfy the predicate, and drops the <c>None</c>s.</summary>
        public IEnumerable<Maybe<TValue>> Where(Func<TValue, bool> predicate)
            => Enumerable.Where(maybes, maybe => maybe.Satisfy(predicate));

        /// <summary>Keeps the values that do not satisfy the predicate, and drops the <c>None</c>s.</summary>
        public IEnumerable<Maybe<TValue>> WhereNot(Func<TValue, bool> predicate)
            => Enumerable.Where(maybes, maybe => maybe.IsSome && !predicate(maybe.SomeValue));
    }

    extension(IEnumerable<IMaybe> maybes)
    {
        /// <summary>Tells if every element has a value.</summary>
        public bool AllSome() => maybes.All(m => m.IsSome);

        /// <summary>Tells if no element has a value.</summary>
        public bool AllNone() => maybes.All(m => m.IsNone);

        /// <summary>Tells if at least one element has a value.</summary>
        public bool AnySome() => maybes.Any(m => m.IsSome);

        /// <summary>Tells if at least one element has no value.</summary>
        public bool AnyNone() => maybes.Any(m => m.IsNone);
    }

    extension<TValue>(IEnumerable<Maybe<TValue>> maybes)
    {
        /// <summary>Tells if every element has a value.</summary>
        public bool AllSome() => maybes.All(m => m.IsSome);

        /// <summary>Tells if no element has a value.</summary>
        public bool AllNone() => maybes.All(m => m.IsNone);

        /// <summary>Tells if at least one element has a value.</summary>
        public bool AnySome() => maybes.Any(m => m.IsSome);

        /// <summary>Tells if at least one element has no value.</summary>
        public bool AnyNone() => maybes.Any(m => m.IsNone);
    }
}
