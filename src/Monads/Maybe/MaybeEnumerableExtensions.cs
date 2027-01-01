using System.Runtime.CompilerServices;

// ReSharper disable MemberCanBePrivate.Global

namespace Bogoware.Monads;

public static class MaybeEnumerableExtensions
{
    /// <summary>
    /// Determines if all <see cref="Maybe{T}"/>s of a sequence are <c>Some</c>s.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AllSome(this IEnumerable<IMaybe> maybes)
        => maybes.All(m => m.IsSome);

    /// <inheritdoc cref="AllSome"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AllSome<TValue>(this IEnumerable<Maybe<TValue>> maybes)
        => maybes.All(m => m.IsSome);

    /// <summary>
    /// Determines if all <see cref="Maybe{T}"/>s of a sequence are <c>None</c>s.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AllNone(this IEnumerable<IMaybe> maybes)
        => maybes.All(m => m.IsNone);

    /// <inheritdoc cref="AllNone"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AllNone<TValue>(this IEnumerable<Maybe<TValue>> maybes)
        => maybes.All(m => m.IsNone);

    /// <summary>
    /// Determines if any <see cref="Maybe{T}"/> of a sequence is <c>Some</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AnySome(this IEnumerable<IMaybe> maybes)
        => maybes.Any(m => m.IsSome);

    /// <inheritdoc cref="AnySome"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AnySome<TValue>(this IEnumerable<Maybe<TValue>> maybes)
        => maybes.Any(m => m.IsSome);

    /// <summary>
    /// Determines if any <see cref="Maybe{T}"/> of a sequence is <c>None</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AnyNone(this IEnumerable<IMaybe> maybes)
        => maybes.Any(m => m.IsNone);

    /// <inheritdoc cref="AnyNone"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AnyNone<TValue>(this IEnumerable<Maybe<TValue>> maybes) => maybes.Any(m => m.IsNone);

    /// <summary>
    /// Extract values from <see cref="Maybe{T}"/>s.
    /// <c>None</c>s are discarded.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<TValue> SelectValues<TValue>(this IEnumerable<Maybe<TValue>> maybes)
        => Enumerable.Where(maybes, m => m.IsSome).Select(m => m.GetValueOrThrow());

    /// <summary>
    /// Bind values via the functor.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Maybe<TNewValue>> BindEach<TValue, TNewValue>(
        this IEnumerable<Maybe<TValue>> maybes, Func<TValue, Maybe<TNewValue>> functor)
        => maybes.Select(m => m.Bind(functor));

    /// <summary>
    /// Maps values via the functor.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(
        this IEnumerable<Maybe<TValue>> maybes, Func<TValue, TNewValue?> functor)
        => maybes.Select(m => m.Map(functor));

    /// <inheritdoc cref="MapEach{TValue,TNewValue}(IEnumerable{Maybe{TValue}},Func{TValue,TNewValue})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(
        this IEnumerable<Maybe<TValue>> maybes, Func<TValue, TNewValue?> functor) where TNewValue : struct
        => maybes.Select(m => m.Map(functor));

    /// <summary>
    /// Matches maybes via the two functors.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<TResult> MatchEach<TValue, TResult>(
        this IEnumerable<Maybe<TValue>> maybes,
        Func<TValue, TResult> mapSuccesses,
        TResult none)
        => maybes.Select(maybe => maybe.Match(mapSuccesses, none));

    /// <summary>
    /// Filters <c>Some</c>s via the predicate.
    /// <c>None</c>s are discarded.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Maybe<TValue>> Where<TValue>(
        this IEnumerable<Maybe<TValue>> maybes, Func<TValue, bool> predicate)
        => maybes.SelectValues().Where(predicate).Select(v => new Maybe<TValue>(v));

    /// <summary>
    /// Filters <c>Some</c>s via negated predicate.
    /// <c>None</c>s are discarded.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Maybe<TValue>> WhereNot<TValue>(
        this IEnumerable<Maybe<TValue>> maybes, Func<TValue, bool> predicate)
        => maybes.SelectValues().Where(v => !predicate(v)).Select(v => new Maybe<TValue>(v));
}
