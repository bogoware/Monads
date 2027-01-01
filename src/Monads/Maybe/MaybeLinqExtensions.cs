namespace Bogoware.Monads;

/// <summary>
/// The LINQ query syntax on a <see cref="Maybe{T}"/>: the result of a query is a <see cref="Maybe{T}"/>.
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
    /// <summary>The <c>select</c> of a query: the same as <c>Map</c>.</summary>
    public static Maybe<TResult> Select<TValue, TResult>(this Maybe<TValue> maybe, Func<TValue, TResult?> selector)
        => maybe.Map(selector);

    /// <summary>The second <c>from</c> of a query: the same as <c>Bind</c> followed by <c>Map</c>.</summary>
    public static Maybe<TResult> SelectMany<TValue, TNext, TResult>(
        this Maybe<TValue> maybe, Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult?> resultSelector)
        => maybe.Bind(value => selector(value).Map(next => resultSelector(value, next)));

    /// <summary>The <c>where</c> of a query: keeps the value if it satisfies the predicate, otherwise gives <c>None</c>.</summary>
    public static Maybe<TValue> Where<TValue>(this Maybe<TValue> maybe, Func<TValue, bool> predicate)
        => maybe.Satisfy(predicate) ? maybe : Maybe<TValue>.None;
}
