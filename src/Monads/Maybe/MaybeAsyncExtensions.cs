using System.Runtime.CompilerServices;

// ReSharper disable UnusedMethodReturnValue.Global

namespace Bogoware.Monads;

public static class MaybeAsyncExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> WithDefault<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        TValue value)
        => (await maybeTask).WithDefault(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> WithDefault<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Func<TValue> value)
        => (await maybeTask).WithDefault(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> WithDefault<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Func<Task<TValue>> value)
        => await (await maybeTask).WithDefault(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<Maybe<TNewValue>> map)
        => (await maybeTask).Bind(map);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<TValue, Maybe<TNewValue>> map)
        => (await maybeTask).Bind(map);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<Task<Maybe<TNewValue>>> map)
        => await (await maybeTask).Bind(map);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(
        this Task<Maybe<TValue>> maybeTask, Func<TValue, Task<Maybe<TNewValue>>> map)
        => await (await maybeTask).Bind(map);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<TResult> Match<TValue, TResult>(
        this Task<Maybe<TValue>> maybeTask,
        TResult newValue,
        TResult none)
        => (await maybeTask).Match(newValue, none);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<TResult> Match<TValue, TResult>(
        this Task<Maybe<TValue>> maybeTask,
        Func<TValue, TResult> value,
        TResult none)
        => (await maybeTask).Match(value, none);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<TResult> Match<TValue, TResult>(
        this Task<Maybe<TValue>> maybeTask,
        Func<TValue, TResult> value,
        Func<TResult> none)
        => (await maybeTask).Match(value, none);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<TResult> Match<TValue, TResult>(
        this Task<Maybe<TValue>> maybeTask,
        Func<TValue, Task<TResult>> value,
        Func<TResult> none)
        => await (await maybeTask).Match(value, none);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<TResult> Match<TValue, TResult>(
        this Task<Maybe<TValue>> maybeTask,
        Func<TValue, TResult> value,
        Func<Task<TResult>> none)
        => await (await maybeTask).Match(value, none);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<TResult> Match<TValue, TResult>(
        this Task<Maybe<TValue>> maybeTask,
        Func<TValue, Task<TResult>> mapValue, TResult none)
        => await (await maybeTask).Match(mapValue, none);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<TResult> Match<TValue, TResult>(
        this Task<Maybe<TValue>> maybeTask,
        Func<TValue, Task<TResult>> value,
        Func<Task<TResult>> none)
        => await (await maybeTask).Match(value, none);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> IfSome<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Action action)
        => (await maybeTask).IfSome(action);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> IfSome<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Action<TValue> action)
        => (await maybeTask).IfSome(action);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> IfSome<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Func<Task> action)
        => await (await maybeTask).IfSome(action);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> IfSome<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Func<TValue, Task> action)
        => await (await maybeTask).IfSome(action);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> IfNone<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Action action)
        => (await maybeTask).IfNone(action);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> IfNone<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Func<Task> action)
        => await (await maybeTask).IfNone(action);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> Execute<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Action<Maybe<TValue>> action)
        => (await maybeTask).Execute(action);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> Execute<TValue>(
        this Task<Maybe<TValue>> maybeTask,
        Func<Maybe<TValue>, Task> action)
        => await (await maybeTask).Execute(action);

    /// <summary>
    /// Evaluate the <c>predicate</c> applied to the value if present.
    /// Return <c>false</c> in case of <c>None</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<bool> Satisfy<TValue>(this Task<Maybe<TValue>> maybe, Func<TValue, bool> predicate)
        => maybe.Match(predicate, false);

    /// <inheritdoc cref="Satisfy{TValue}(System.Threading.Tasks.Task{Bogoware.Monads.Maybe{TValue}},System.Func{TValue,bool})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<bool> Satisfy<TValue>(this Task<Maybe<TValue>> maybe, Func<TValue, Task<bool>> predicate)
        => maybe.Match(predicate, false);

    
    /// <inheritdoc cref="M:Bogoware.Monads.MaybeExtensions.MapToResult``1(Bogoware.Monads.Maybe{``0})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TValue>> MapToResult<TValue>(this Task<Maybe<TValue>> maybeTask)
    {
        var maybe = await maybeTask;
        return maybe.MapToResult();
    }
    
    /// <inheritdoc cref="M:Bogoware.Monads.MaybeExtensions.MapToResult``1(Bogoware.Monads.Maybe{``0},System.Func{Bogoware.Monads.Error})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TValue>> MapToResult<TValue>(this Task<Maybe<TValue>> maybeTask, Func<Error> errorFunc)
    {
        var maybe = await maybeTask;
        return maybe.MapToResult(errorFunc);
    }


    /// <inheritdoc cref="M:Bogoware.Monads.MaybeExtensions.MapToResult``1(Bogoware.Monads.Maybe{``0},System.Func{Bogoware.Monads.Error})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TValue>> MapToResult<TValue>(this Task<Maybe<TValue>> maybeTask, Func<Task<Error>> errorFunc)
    {
        var maybe = await maybeTask;
        return await maybe.MapToResult(errorFunc);
    }
}
