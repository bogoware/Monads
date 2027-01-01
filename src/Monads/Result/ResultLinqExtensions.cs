namespace Bogoware.Monads;

/// <summary>
/// The LINQ query syntax on a <see cref="Result{TValue}"/>: the result of a query is a <see cref="Result{TValue}"/> that
/// keeps the first error. There is no <c>where</c>, because a condition that fails needs an error: use <c>Ensure</c>.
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
    /// <summary>The <c>select</c> of a query: the same as <c>Map</c>.</summary>
    public static Result<TResult> Select<TValue, TResult>(this Result<TValue> result, Func<TValue, TResult> selector)
        => result.Map(selector);

    /// <summary>The second <c>from</c> of a query: the same as <c>Bind</c> followed by <c>Map</c>.</summary>
    public static Result<TResult> SelectMany<TValue, TNext, TResult>(
        this Result<TValue> result, Func<TValue, Result<TNext>> selector, Func<TValue, TNext, TResult> resultSelector)
        => result.Bind(value => selector(value).Map(next => resultSelector(value, next)));
}
