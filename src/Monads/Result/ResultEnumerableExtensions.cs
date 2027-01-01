namespace Bogoware.Monads;

/// <summary>The operations on a sequence of <see cref="Result{TValue}"/>s.</summary>
public static class ResultEnumerableExtensions
{
    extension<TValue>(IEnumerable<Result<TValue>> results)
    {
        /// <summary>Takes the values out, and drops the failures.</summary>
        public IEnumerable<TValue> SelectValues()
            => Enumerable.Where(results, result => result.IsSuccess).Select(result => result.SuccessValue);

        /// <summary>Maps the values to new ones; a failure keeps its error.</summary>
        public IEnumerable<Result<TNewValue>> MapEach<TNewValue>(Func<TValue, TNewValue> map) => results.Select(result => result.Map(map));

        /// <summary>Goes on from each value with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its error.</summary>
        public IEnumerable<Result<TNewValue>> BindEach<TNewValue>(Func<TValue, Result<TNewValue>> map)
            => results.Select(result => result.Bind(map));

        /// <summary>Gives the result of the first function on each value, and of the second one on each error.</summary>
        public IEnumerable<TResult> MatchEach<TResult>(Func<TValue, TResult> success, Func<Error, TResult> failure)
            => results.Select(result => result.Match(success, failure));

        /// <summary>Gives the result of the function on each value, or the second argument for a failure.</summary>
        public IEnumerable<TResult> MatchEach<TResult>(Func<TValue, TResult> success, TResult failure)
            => results.Select(result => result.Match(success, failure));

        /// <summary>Gives the result of the first function on each value, and of the second one for a failure.</summary>
        public IEnumerable<TResult> MatchEach<TResult>(Func<TValue, TResult> success, Func<TResult> failure)
            => results.Select(result => result.Match(success, failure));

        /// <summary>Keeps the values that satisfy the predicate, and drops the failures.</summary>
        public IEnumerable<Result<TValue>> Where(Func<TValue, bool> predicate)
            => Enumerable.Where(results, result => result.Satisfy(predicate));

        /// <summary>Keeps the values that do not satisfy the predicate, and drops the failures.</summary>
        public IEnumerable<Result<TValue>> WhereNot(Func<TValue, bool> predicate)
            => Enumerable.Where(results, result => result.IsSuccess && !predicate(result.SuccessValue));

        /// <summary>
        /// Turns a sequence of results into the result of a sequence: a success with all the values, or a failure with an
        /// <see cref="AggregateError"/> of all the errors. The sequence is read once, when the method is called.
        /// </summary>
        public Result<IEnumerable<TValue>> AggregateResults()
        {
            List<TValue>? values = null;
            List<Error>? errors = null;
            foreach (var result in results)
            {
                if (result.IsFailure) (errors ??= []).Add(result.FailureError);
                else if (errors is null)
                    (values ??= new(results.TryGetNonEnumeratedCount(out var count) ? count : 0)).Add(result.SuccessValue);
            }

            return errors is null ? Result.Success<IEnumerable<TValue>>((values ?? []).AsReadOnly()) : new AggregateError(errors);
        }
    }

    extension(IEnumerable<IResult> results)
    {
        /// <summary>Tells if every element is a success.</summary>
        public bool AllSuccess() => results.All(r => r.IsSuccess);

        /// <summary>Tells if every element is a failure.</summary>
        public bool AllFailure() => results.All(r => r.IsFailure);

        /// <summary>Tells if at least one element is a success.</summary>
        public bool AnySuccess() => results.Any(r => r.IsSuccess);

        /// <summary>Tells if at least one element is a failure.</summary>
        public bool AnyFailure() => results.Any(r => r.IsFailure);
    }

    extension<TValue>(IEnumerable<Result<TValue>> results)
    {
        /// <summary>Tells if every element is a success.</summary>
        public bool AllSuccess() => results.All(r => r.IsSuccess);

        /// <summary>Tells if every element is a failure.</summary>
        public bool AllFailure() => results.All(r => r.IsFailure);

        /// <summary>Tells if at least one element is a success.</summary>
        public bool AnySuccess() => results.Any(r => r.IsSuccess);

        /// <summary>Tells if at least one element is a failure.</summary>
        public bool AnyFailure() => results.Any(r => r.IsFailure);
    }
}
