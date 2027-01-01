using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>
/// The <c>Map</c> of a <see cref="Maybe{T}"/> that does not use its value. Each function that returns a value has a
/// second overload for the nullable value types, so that an <c>int?</c> gives a <c>Maybe&lt;int&gt;</c>.
/// </summary>
public static class MaybeMapExtensions
{
    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<TNewValue> Map<TValue, TNewValue>(this Maybe<TValue> maybe, TNewValue? value)
        => maybe.IsSome ? Maybe.From(value) : Maybe<TNewValue>.None;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<TNewValue> Map<TValue, TNewValue>(this Maybe<TValue> maybe, Func<TNewValue?> map)
        => maybe.IsSome ? Maybe.From(map()) : Maybe<TNewValue>.None;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(this Maybe<TValue> maybe, Func<Task<TNewValue?>> map)
        => maybe.IsSome ? Maybe.From(await map()) : Maybe<TNewValue>.None;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<TNewValue> Map<TValue, TNewValue>(this Maybe<TValue> maybe, TNewValue? value) where TNewValue : struct
        => maybe.IsSome ? Maybe.From(value) : Maybe<TNewValue>.None;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<TNewValue> Map<TValue, TNewValue>(this Maybe<TValue> maybe, Func<TNewValue?> map) where TNewValue : struct
        => maybe.IsSome ? Maybe.From(map()) : Maybe<TNewValue>.None;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(this Maybe<TValue> maybe, Func<Task<TNewValue?>> map) where TNewValue : struct
        => maybe.IsSome ? Maybe.From(await map()) : Maybe<TNewValue>.None;

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    public static Maybe<Unit> Map<TValue>(this Maybe<TValue> maybe, Action action)
    {
        if (maybe.IsNone) return Maybe<Unit>.None;
        action();
        return Maybe.Some(Unit.Instance);
    }

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    public static async Task<Maybe<Unit>> Map<TValue>(this Maybe<TValue> maybe, Func<Task> action)
    {
        if (maybe.IsNone) return Maybe<Unit>.None;
        await action();
        return Maybe.Some(Unit.Instance);
    }
}
