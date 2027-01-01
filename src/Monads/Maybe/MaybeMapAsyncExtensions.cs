using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>
/// The <c>Map</c> of a <see cref="Task"/> that returns a <see cref="Maybe{T}"/>, with the overloads of
/// <see cref="Maybe{T}"/> and <see cref="MaybeMapExtensions"/>.
/// </summary>
public static class MaybeMapAsyncExtensions
{
    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<TNewValue?> map)
        => (await maybeTask).Map(map);

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<TValue, TNewValue?> map)
        => (await maybeTask).Map(map);

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<Task<TNewValue?>> map)
        => await (await maybeTask).Map(map);

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<TValue, Task<TNewValue?>> map)
        => await (await maybeTask).Map(map);

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<TNewValue?> map) where TNewValue : struct
        => (await maybeTask).Map(map);

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<TValue, TNewValue?> map) where TNewValue : struct
        => (await maybeTask).Map(map);

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<Task<TNewValue?>> map) where TNewValue : struct
        => await (await maybeTask).Map(map);

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<TValue, Task<TNewValue?>> map) where TNewValue : struct
        => await (await maybeTask).Map(map);

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<Unit>> Map<TValue>(this Task<Maybe<TValue>> maybeTask, Action action)
        => (await maybeTask).Map(action);

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<Unit>> Map<TValue>(this Task<Maybe<TValue>> maybeTask, Action<TValue> action)
        => (await maybeTask).Map(action);

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<Unit>> Map<TValue>(this Task<Maybe<TValue>> maybeTask, Func<Task> action)
        => await (await maybeTask).Map(action);

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<Unit>> Map<TValue>(this Task<Maybe<TValue>> maybeTask, Func<TValue, Task> action)
        => await (await maybeTask).Map(action);
}
