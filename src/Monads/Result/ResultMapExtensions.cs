using System.Runtime.CompilerServices;
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global

namespace Bogoware.Monads;

public static partial class ResultMapExtensions
{
    /*
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(
		this Task<Result<TValue>> result, TNewValue newValue)
		=> (await result).Map(newValue);
	*/

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<Unit> MapToUnit<TValue>(this Result<TValue> result)
        => result.Map(_ => { });

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<Unit>> MapToUnit<TValue>(this Task<Result<TValue>> result)
        => (await result).Map(_ => { });

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(
        this Task<Result<TValue>> result, Func<TNewValue> functor)
        => (await result).Map(functor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [OverloadResolutionPriority(1)]
    public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(
        this Task<Result<TValue>> result, Func<Task<TNewValue>> functor)
        => await (await result).Map(functor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(
        this Task<Result<TValue>> result, Func<TValue, TNewValue> functor)
        => (await result).Map(functor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [OverloadResolutionPriority(1)]
    public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(
        this Task<Result<TValue>> result,
        Func<TValue, Task<TNewValue>> functor)
        => await (await result).Map(functor);


    /// <inheritdoc cref="M:Bogoware.Monads.Result`1.Map(System.Action)"/>
    public static async Task<Result<Unit>> Map<TValue>(this Task<Result<TValue>> resultTask, Action functor)
        => (await resultTask).Map(functor);

    /// <inheritdoc cref="M:Bogoware.Monads.Result`1.Map(System.Action)"/>
    [OverloadResolutionPriority(1)]
    public static async Task<Result<Unit>> Map<TValue>(this Task<Result<TValue>> resultTask, Func<Task> functor)
        => await (await resultTask).Map(functor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<Unit>> Map<TValue>(
        this Task<Result<TValue>> resultTask,
        Action<TValue> functor)
    {
        var result = await resultTask;
        if (result.IsFailure) return Result.Failure<Unit>(result.GetErrorOrThrow());
        functor(result.GetValueOrThrow());
        return Result.Unit;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [OverloadResolutionPriority(1)]
    public static async Task<Result<Unit>> Map<TValue>(
        this Task<Result<TValue>> resultTask,
        Func<TValue, Task> functor)
    {
        var result = await resultTask;
        if (result.IsFailure) return Result.Failure<Unit>(result.GetErrorOrThrow());
        await functor(result.GetValueOrThrow());
        return Result.Unit;
    }
}
