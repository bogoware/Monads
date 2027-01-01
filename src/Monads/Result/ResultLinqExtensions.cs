namespace Bogoware.Monads;

/// <summary>
/// The LINQ query syntax on a <see cref="Result{TValue}"/> and on a task of it: the result of a query is a
/// <see cref="Result{TValue}"/> that keeps the first error, or a task of it if one of the sources is a task. There is no
/// <c>where</c>, because a condition that fails needs an error: use <c>Ensure</c>.
/// </summary>
/// <example>
/// <code>
/// Result&lt;Order&gt; order =
///     from customer in LoadCustomer(id)
///     from cart in LoadCart(customer)
///     select new Order(customer, cart);
/// </code>
/// </example>
public static class ResultLinqExtensions
{
    extension<TValue>(Result<TValue> result)
    {
        /// <summary>The <c>select</c> of a query: the same as <c>Map</c>.</summary>
        public Result<TResult> Select<TResult>(Func<TValue, TResult> selector) => result.Map(selector);

        /// <summary>The second <c>from</c> of a query: the same as <c>Bind</c> followed by <c>Map</c>.</summary>
        public Result<TResult> SelectMany<TNext, TResult>(
            Func<TValue, Result<TNext>> selector, Func<TValue, TNext, TResult> resultSelector)
            => result.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>The second <c>from</c> of a query, when it is a task.</summary>
        public Task<Result<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Task<Result<TNext>>> selector, Func<TValue, TNext, TResult> resultSelector)
            => result.Bind(value => selector(value).Map(next => resultSelector(value, next)));
    }

    extension<TValue>(Task<Result<TValue>> resultTask)
    {
        /// <summary>The <c>select</c> of a query: the same as <c>Map</c>.</summary>
        public Task<Result<TResult>> Select<TResult>(Func<TValue, TResult> selector) => resultTask.Map(selector);

        /// <summary>The second <c>from</c> of a query: the same as <c>Bind</c> followed by <c>Map</c>.</summary>
        public Task<Result<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Result<TNext>> selector, Func<TValue, TNext, TResult> resultSelector)
            => resultTask.Bind(value => selector(value).Map(next => resultSelector(value, next)));

        /// <summary>The second <c>from</c> of a query, when it is a task.</summary>
        public Task<Result<TResult>> SelectMany<TNext, TResult>(
            Func<TValue, Task<Result<TNext>>> selector, Func<TValue, TNext, TResult> resultSelector)
            => resultTask.Bind(value => selector(value).Map(next => resultSelector(value, next)));
    }
}
