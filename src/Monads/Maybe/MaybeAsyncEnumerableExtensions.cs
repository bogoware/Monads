using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>
/// The operations of <see cref="MaybeEnumerableExtensions"/> on an asynchronous stream.
/// </summary>
/// <remarks>
/// The transformations are lazy, keep the order and read an element at a time. They take no cancellation token: give
/// it once, at the end of the chain, with <c>WithCancellation</c>, and it reaches the source and the functions that
/// accept a token. An asynchronous function is either one of the value that returns a <see cref="Task"/>, or one of the
/// value and the token that returns a <see cref="ValueTask"/>; write an <c>async</c> lambda around any other. The predicates read the stream, so they take a token and stop at the element that decides.
/// </remarks>
public static class MaybeAsyncEnumerableExtensions
{
    extension<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes)
    {
        /// <summary>Determines if all the elements are <c>Some</c>s.</summary>
        public Task<bool> AllSome(CancellationToken cancellationToken = default)
            => All(maybes, m => m.IsSome, cancellationToken);

        /// <summary>Determines if all the elements are <c>None</c>s.</summary>
        public Task<bool> AllNone(CancellationToken cancellationToken = default)
            => All(maybes, m => m.IsNone, cancellationToken);

        /// <summary>Determines if any element is <c>Some</c>.</summary>
        public Task<bool> AnySome(CancellationToken cancellationToken = default)
            => Any(maybes, m => m.IsSome, cancellationToken);

        /// <summary>Determines if any element is <c>None</c>.</summary>
        public Task<bool> AnyNone(CancellationToken cancellationToken = default)
            => Any(maybes, m => m.IsNone, cancellationToken);

        /// <summary>Extracts the values, discarding the <c>None</c>s.</summary>
        public IAsyncEnumerable<TValue> SelectValues()
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            return Values(maybes);
        }

        /// <summary>Maps each value; the <c>None</c>s keep their position, and <c>null</c> becomes <c>None</c>.</summary>
        /// <param name="functor">The function to apply to each value.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> MapEach<TNewValue>(Func<TValue, TNewValue?> functor)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, m => m.Map(functor));
        }

        /// <summary>Maps each value; the <c>None</c>s keep their position, and <c>null</c> becomes <c>None</c>.</summary>
        /// <param name="functor">The function to apply to each value, awaited before the next element is read.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> MapEach<TNewValue>(Func<TValue, Task<TNewValue>> functor)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, (m, _) => new ValueTask<Maybe<TNewValue>>(m.Map(functor!)));
        }

        /// <summary>Maps each value; the <c>None</c>s keep their position, and <c>null</c> becomes <c>None</c>.</summary>
        /// <param name="functor">The function to apply to each value; it receives the token given to <c>WithCancellation</c>.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> MapEach<TNewValue>(Func<TValue, CancellationToken, ValueTask<TNewValue>> functor)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, async (m, token) =>
                m.IsSome ? Maybe.From(await functor(m.GetValueOrThrow(), token)) : Maybe<TNewValue>.None);
        }

        /// <summary>Maps each value; the <c>None</c>s keep their position, and <c>null</c> becomes <c>None</c>.</summary>
        /// <param name="functor">The function to apply to each value.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> MapEach<TNewValue>(Func<TValue, TNewValue?> functor) where TNewValue : struct
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, m => m.Map(functor));
        }

        /// <summary>Maps each value; the <c>None</c>s keep their position, and <c>null</c> becomes <c>None</c>.</summary>
        /// <param name="functor">The function to apply to each value, awaited before the next element is read.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> MapEach<TNewValue>(Func<TValue, Task<TNewValue?>> functor) where TNewValue : struct
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, (m, _) => new ValueTask<Maybe<TNewValue>>(m.Map(functor)));
        }

        /// <summary>Maps each value; the <c>None</c>s keep their position, and <c>null</c> becomes <c>None</c>.</summary>
        /// <param name="functor">The function to apply to each value; it receives the token given to <c>WithCancellation</c>.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> MapEach<TNewValue>(Func<TValue, CancellationToken, ValueTask<TNewValue?>> functor) where TNewValue : struct
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, async (m, token) =>
                m.IsSome ? Maybe.From(await functor(m.GetValueOrThrow(), token)) : Maybe<TNewValue>.None);
        }

        /// <summary>Binds each value; the <c>None</c>s keep their position.</summary>
        /// <param name="functor">The function to apply to each value.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> BindEach<TNewValue>(Func<TValue, Maybe<TNewValue>> functor)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, m => m.Bind(functor));
        }

        /// <summary>Binds each value; the <c>None</c>s keep their position.</summary>
        /// <param name="functor">The function to apply to each value, awaited before the next element is read.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> BindEach<TNewValue>(Func<TValue, Task<Maybe<TNewValue>>> functor)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, (m, _) => new ValueTask<Maybe<TNewValue>>(m.Bind(functor)));
        }

        /// <summary>Binds each value; the <c>None</c>s keep their position.</summary>
        /// <param name="functor">The function to apply to each value; it receives the token given to <c>WithCancellation</c>.</param>
        public IAsyncEnumerable<Maybe<TNewValue>> BindEach<TNewValue>(Func<TValue, CancellationToken, ValueTask<Maybe<TNewValue>>> functor)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(functor, nameof(functor));
            return Select(maybes, async (m, token) =>
                m.IsSome ? await functor(m.GetValueOrThrow(), token) : Maybe<TNewValue>.None);
        }

        /// <summary>Maps each value, and replaces each <c>None</c> with <paramref name="none"/>.</summary>
        /// <param name="mapSuccesses">The function to apply to each value.</param>
        /// <param name="none">The result for a <c>None</c>.</param>
        public IAsyncEnumerable<TResult> MatchEach<TResult>(Func<TValue, TResult> mapSuccesses, TResult none)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(mapSuccesses, nameof(mapSuccesses));
            return Select(maybes, m => m.Match(mapSuccesses, none));
        }

        /// <summary>Maps each value, and replaces each <c>None</c> with <paramref name="none"/>.</summary>
        /// <param name="mapSuccesses">The function to apply to each value, awaited before the next element is read.</param>
        /// <param name="none">The result for a <c>None</c>.</param>
        public IAsyncEnumerable<TResult> MatchEach<TResult>(Func<TValue, Task<TResult>> mapSuccesses, TResult none)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(mapSuccesses, nameof(mapSuccesses));
            return Select(maybes, (m, _) => new ValueTask<TResult>(m.Match(mapSuccesses, none)));
        }

        /// <summary>Maps each value, and replaces each <c>None</c> with <paramref name="none"/>.</summary>
        public IAsyncEnumerable<TResult> MatchEach<TResult>(
            Func<TValue, CancellationToken, ValueTask<TResult>> mapSuccesses, TResult none)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(mapSuccesses, nameof(mapSuccesses));
            return Select(maybes, async (m, token) => m.IsSome ? await mapSuccesses(m.GetValueOrThrow(), token) : none);
        }

        /// <summary>Maps each value, and replaces each <c>None</c> with the result of <paramref name="none"/>.</summary>
        /// <param name="mapSuccesses">The function to apply to each value.</param>
        /// <param name="none">The function to call for each <c>None</c>.</param>
        public IAsyncEnumerable<TResult> MatchEach<TResult>(Func<TValue, TResult> mapSuccesses, Func<TResult> none)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(mapSuccesses, nameof(mapSuccesses));
            ArgumentNullException.ThrowIfNull(none, nameof(none));
            return Select(maybes, m => m.Match(mapSuccesses, none));
        }

        /// <summary>Maps each value, and replaces each <c>None</c> with the result of <paramref name="none"/>.</summary>
        /// <param name="mapSuccesses">The function to apply to each value, awaited before the next element is read.</param>
        /// <param name="none">The function to call for each <c>None</c>.</param>
        public IAsyncEnumerable<TResult> MatchEach<TResult>(Func<TValue, Task<TResult>> mapSuccesses, Func<TResult> none)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(mapSuccesses, nameof(mapSuccesses));
            ArgumentNullException.ThrowIfNull(none, nameof(none));
            return Select(maybes, (m, _) => new ValueTask<TResult>(m.Match(mapSuccesses, none)));
        }

        /// <summary>Maps each value, and replaces each <c>None</c> with the result of <paramref name="none"/>.</summary>
        public IAsyncEnumerable<TResult> MatchEach<TResult>(
            Func<TValue, CancellationToken, ValueTask<TResult>> mapSuccesses, Func<TResult> none)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(mapSuccesses, nameof(mapSuccesses));
            ArgumentNullException.ThrowIfNull(none, nameof(none));
            return Select(maybes, async (m, token) => m.IsSome ? await mapSuccesses(m.GetValueOrThrow(), token) : none());
        }

        /// <summary>Maps each value, and replaces each <c>None</c> with the result of <paramref name="none"/>.</summary>
        /// <param name="mapSuccesses">The function to apply to each value, awaited before the next element is read.</param>
        /// <param name="none">The function to call for each <c>None</c>, awaited before the next element is read.</param>
        public IAsyncEnumerable<TResult> MatchEach<TResult>(Func<TValue, Task<TResult>> mapSuccesses, Func<Task<TResult>> none)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(mapSuccesses, nameof(mapSuccesses));
            ArgumentNullException.ThrowIfNull(none, nameof(none));
            return Select(maybes, (m, _) => new ValueTask<TResult>(m.Match(mapSuccesses, none)));
        }

        /// <summary>Maps each value, and replaces each <c>None</c> with the result of <paramref name="none"/>.</summary>
        public IAsyncEnumerable<TResult> MatchEach<TResult>(
            Func<TValue, CancellationToken, ValueTask<TResult>> mapSuccesses, Func<Task<TResult>> none)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(mapSuccesses, nameof(mapSuccesses));
            ArgumentNullException.ThrowIfNull(none, nameof(none));
            return Select(maybes, async (m, token) => m.IsSome ? await mapSuccesses(m.GetValueOrThrow(), token) : await none());
        }

        /// <summary>Keeps the values that satisfy the predicate, discarding the <c>None</c>s.</summary>
        /// <param name="predicate">The condition on the value.</param>
        public IAsyncEnumerable<Maybe<TValue>> Where(Func<TValue, bool> predicate)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
            return Filter(maybes, (value, _) => new ValueTask<bool>(predicate(value)), true);
        }

        /// <summary>Keeps the values that satisfy the predicate, discarding the <c>None</c>s.</summary>
        /// <param name="predicate">The condition on the value, awaited before the next element is read.</param>
        public IAsyncEnumerable<Maybe<TValue>> Where(Func<TValue, Task<bool>> predicate)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
            return Filter(maybes, (value, _) => new ValueTask<bool>(predicate(value)), true);
        }

        /// <summary>Keeps the values that satisfy the predicate, discarding the <c>None</c>s.</summary>
        /// <param name="predicate">The condition on the value; it receives the token given to <c>WithCancellation</c>.</param>
        public IAsyncEnumerable<Maybe<TValue>> Where(Func<TValue, CancellationToken, ValueTask<bool>> predicate)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
            return Filter(maybes, predicate, true);
        }

        /// <summary>Keeps the values that do not satisfy the predicate, discarding the <c>None</c>s.</summary>
        /// <param name="predicate">The condition on the value.</param>
        public IAsyncEnumerable<Maybe<TValue>> WhereNot(Func<TValue, bool> predicate)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
            return Filter(maybes, (value, _) => new ValueTask<bool>(predicate(value)), false);
        }

        /// <summary>Keeps the values that do not satisfy the predicate, discarding the <c>None</c>s.</summary>
        /// <param name="predicate">The condition on the value, awaited before the next element is read.</param>
        public IAsyncEnumerable<Maybe<TValue>> WhereNot(Func<TValue, Task<bool>> predicate)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
            return Filter(maybes, (value, _) => new ValueTask<bool>(predicate(value)), false);
        }

        /// <summary>Keeps the values that do not satisfy the predicate, discarding the <c>None</c>s.</summary>
        /// <param name="predicate">The condition on the value; it receives the token given to <c>WithCancellation</c>.</param>
        public IAsyncEnumerable<Maybe<TValue>> WhereNot(Func<TValue, CancellationToken, ValueTask<bool>> predicate)
        {
            ArgumentNullException.ThrowIfNull(maybes, nameof(maybes));
            ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
            return Filter(maybes, predicate, false);
        }
    }

    extension(IAsyncEnumerable<IMaybe> maybes)
    {
        /// <summary>Determines if all the elements are <c>Some</c>s.</summary>
        public Task<bool> AllSome(CancellationToken cancellationToken = default)
            => All(maybes, m => m.IsSome, cancellationToken);

        /// <summary>Determines if all the elements are <c>None</c>s.</summary>
        public Task<bool> AllNone(CancellationToken cancellationToken = default)
            => All(maybes, m => m.IsNone, cancellationToken);

        /// <summary>Determines if any element is <c>Some</c>.</summary>
        public Task<bool> AnySome(CancellationToken cancellationToken = default)
            => Any(maybes, m => m.IsSome, cancellationToken);

        /// <summary>Determines if any element is <c>None</c>.</summary>
        public Task<bool> AnyNone(CancellationToken cancellationToken = default)
            => Any(maybes, m => m.IsNone, cancellationToken);
    }

    private static Task<bool> All<T>(IAsyncEnumerable<T> source, Func<T, bool> predicate, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(source, "maybes");
        return Read();

        async Task<bool> Read()
        {
            await foreach (var element in source.WithCancellation(token))
                if (!predicate(element)) return false;

            return true;
        }
    }

    private static Task<bool> Any<T>(IAsyncEnumerable<T> source, Func<T, bool> predicate, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(source, "maybes");
        return Read();

        async Task<bool> Read()
        {
            await foreach (var element in source.WithCancellation(token))
                if (predicate(element)) return true;

            return false;
        }
    }

    private static async IAsyncEnumerable<TValue> Values<TValue>(
        IAsyncEnumerable<Maybe<TValue>> source, [EnumeratorCancellation] CancellationToken token = default)
    {
        await foreach (var maybe in source.WithCancellation(token))
            if (maybe.IsSome) yield return maybe.GetValueOrThrow();
    }

    private static async IAsyncEnumerable<TResult> Select<T, TResult>(
        IAsyncEnumerable<T> source, Func<T, TResult> selector, [EnumeratorCancellation] CancellationToken token = default)
    {
        await foreach (var element in source.WithCancellation(token)) yield return selector(element);
    }

    private static async IAsyncEnumerable<TResult> Select<T, TResult>(
        IAsyncEnumerable<T> source, Func<T, CancellationToken, ValueTask<TResult>> selector,
        [EnumeratorCancellation] CancellationToken token = default)
    {
        await foreach (var element in source.WithCancellation(token)) yield return await selector(element, token);
    }

    private static async IAsyncEnumerable<Maybe<TValue>> Filter<TValue>(
        IAsyncEnumerable<Maybe<TValue>> source, Func<TValue, CancellationToken, ValueTask<bool>> predicate,
        bool kept, [EnumeratorCancellation] CancellationToken token = default)
    {
        await foreach (var maybe in source.WithCancellation(token))
            if (maybe.IsSome && await predicate(maybe.GetValueOrThrow(), token) == kept) yield return maybe;
    }
}
