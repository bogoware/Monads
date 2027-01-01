namespace Bogoware.Monads;

/// <summary>
/// The LINQ query syntax on a <see cref="Maybe{T}"/> and on a task of it: the result of a query is a <see cref="Maybe{T}"/>,
/// or a task of it if one of the sources is a task.
/// </summary>
/// <example>
/// <code>
/// Maybe&lt;string&gt; label =
///     from author in FindAuthor(id)
///     from book in FindLatestBook(author)
///     select $"{book.Title}, by {author.Name}";
/// </code>
/// </example>
public static class MaybeLinqExtensions
{
    extension<TValue>(Maybe<TValue> maybe)
    {
        /// <summary>The <c>select</c> of a query: the same as <c>Map</c>.</summary>
        public Maybe<TResult> Select<TResult>(Func<TValue, TResult?> selector) => maybe.Map(selector);

        /// <summary>The second <c>from</c> of a query: the same as <c>Bind</c> followed by <c>Map</c>.</summary>
        public Maybe<TResult> SelectMany<TNext, TResult>(
            Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult?> resultSelector)
            => maybe.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>The second <c>from</c> of a query, when it is a task.</summary>
        public Task<Maybe<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Task<Maybe<TNext>>> selector, Func<TValue, TNext, TResult?> resultSelector)
            => maybe.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>The <c>select</c> of a query: the same as <c>Map</c>.</summary>
        public Maybe<TResult> Select<TResult>(Func<TValue, TResult?> selector) where TResult : struct => maybe.Map(selector);

        /// <summary>The second <c>from</c> of a query: the same as <c>Bind</c> followed by <c>Map</c>.</summary>
        public Maybe<TResult> SelectMany<TNext, TResult>(
            Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult?> resultSelector) where TResult : struct
            => maybe.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>The second <c>from</c> of a query, when it is a task.</summary>
        public Task<Maybe<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Task<Maybe<TNext>>> selector, Func<TValue, TNext, TResult?> resultSelector) where TResult : struct
            => maybe.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>
        /// The <c>where</c> of a query: keeps the value if it satisfies the predicate, otherwise gives
        /// <c>None</c>.
        /// </summary>
        public Maybe<TValue> Where(Func<TValue, bool> predicate) => maybe.Satisfy(predicate) ? maybe : default;

        /// <summary>Keeps the value if it satisfies the predicate, otherwise gives <c>None</c>.</summary>
        public async Task<Maybe<TValue>> Where(Func<TValue, Task<bool>> predicate) => await maybe.Satisfy(predicate) ? maybe : default;
    }

    extension<TValue>(Task<Maybe<TValue>> maybeTask)
    {
        /// <summary>The <c>select</c> of a query: the same as <c>Map</c>.</summary>
        public Task<Maybe<TResult>> Select<TResult>(Func<TValue, TResult?> selector) => maybeTask.Map(selector);

        /// <summary>The second <c>from</c> of a query: the same as <c>Bind</c> followed by <c>Map</c>.</summary>
        public Task<Maybe<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult?> resultSelector)
            => maybeTask.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>The second <c>from</c> of a query, when it is a task.</summary>
        public Task<Maybe<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Task<Maybe<TNext>>> selector, Func<TValue, TNext, TResult?> resultSelector)
            => maybeTask.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>The <c>select</c> of a query: the same as <c>Map</c>.</summary>
        public Task<Maybe<TResult>> Select<TResult>(Func<TValue, TResult?> selector) where TResult : struct => maybeTask.Map(selector);

        /// <summary>The second <c>from</c> of a query: the same as <c>Bind</c> followed by <c>Map</c>.</summary>
        public Task<Maybe<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult?> resultSelector) where TResult : struct
            => maybeTask.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>The second <c>from</c> of a query, when it is a task.</summary>
        public Task<Maybe<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Task<Maybe<TNext>>> selector, Func<TValue, TNext, TResult?> resultSelector) where TResult : struct
            => maybeTask.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>
        /// The <c>where</c> of a query: keeps the value if it satisfies the predicate, otherwise gives
        /// <c>None</c>.
        /// </summary>
        public async Task<Maybe<TValue>> Where(Func<TValue, bool> predicate) => (await maybeTask).Where(predicate);

        /// <summary>Keeps the value if it satisfies the predicate, otherwise gives <c>None</c>.</summary>
        public async Task<Maybe<TValue>> Where(Func<TValue, Task<bool>> predicate)
        {
            var maybe = await maybeTask;
            return await maybe.Satisfy(predicate) ? maybe : default;
        }
    }
}
