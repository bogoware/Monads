using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>
/// Operations on asynchronous sequences of optional values.
/// </summary>
public static class MaybeAsyncEnumerableExtensions
{
    /// <summary>Determines whether every element is <c>Some</c>.</summary>
    public static async Task<bool> AllSome<TMaybe>(
        this IAsyncEnumerable<TMaybe> maybes, CancellationToken cancellationToken = default)
        where TMaybe : IMaybe
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            if (!maybe.IsSome) return false;

        return true;
    }

    /// <summary>Determines whether every element is <c>None</c>.</summary>
    public static async Task<bool> AllNone<TMaybe>(
        this IAsyncEnumerable<TMaybe> maybes, CancellationToken cancellationToken = default)
        where TMaybe : IMaybe
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            if (!maybe.IsNone) return false;

        return true;
    }

    /// <summary>Determines whether any element is <c>Some</c>.</summary>
    public static async Task<bool> AnySome<TMaybe>(
        this IAsyncEnumerable<TMaybe> maybes, CancellationToken cancellationToken = default)
        where TMaybe : IMaybe
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            if (maybe.IsSome) return true;

        return false;
    }

    /// <summary>Determines whether any element is <c>None</c>.</summary>
    public static async Task<bool> AnyNone<TMaybe>(
        this IAsyncEnumerable<TMaybe> maybes, CancellationToken cancellationToken = default)
        where TMaybe : IMaybe
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            if (maybe.IsNone) return true;

        return false;
    }

    /// <summary>Extracts the values of <c>Some</c> elements, discarding <c>None</c> elements.</summary>
    public static async IAsyncEnumerable<TValue> SelectValues<TValue>(
        this IAsyncEnumerable<Maybe<TValue>> maybes,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
        where TValue : class
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            if (maybe.Value is { } value) yield return value;
    }

    /// <summary>Binds each value via the functor, preserving <c>None</c> elements.</summary>
    public static async IAsyncEnumerable<Maybe<TNewValue>> BindEach<TValue, TNewValue>(
        this IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Maybe<TNewValue>> functor,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
        where TValue : class
        where TNewValue : class
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            yield return maybe.Bind(functor);
    }

    /// <summary>Maps each value via the functor, preserving <c>None</c> elements.</summary>
    public static async IAsyncEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(
        this IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, TNewValue> functor,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
        where TValue : class
        where TNewValue : class
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            yield return maybe.Map(functor);
    }

    /// <summary>Maps each value and substitutes <paramref name="none"/> for each <c>None</c>.</summary>
    public static async IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(
        this IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, TResult> mapSuccesses, TResult none,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
        where TValue : class
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            yield return maybe.Match(mapSuccesses, none);
    }

    /// <summary>Keeps only <c>Some</c> elements whose values satisfy the predicate.</summary>
    public static async IAsyncEnumerable<Maybe<TValue>> Where<TValue>(
        this IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, bool> predicate,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
        where TValue : class
    {
        await foreach (var maybe in maybes.WithCancellation(cancellationToken))
            if (maybe.Value is { } value && predicate(value)) yield return maybe;
    }

    /// <summary>Keeps only <c>Some</c> elements whose values do not satisfy the predicate.</summary>
    public static IAsyncEnumerable<Maybe<TValue>> WhereNot<TValue>(
        this IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, bool> predicate,
        CancellationToken cancellationToken = default)
        where TValue : class
        => Where(maybes, value => !predicate(value), cancellationToken);
}
