#if NET9_0_OR_GREATER
namespace Bogoware.Monads;

// The functions that return a ValueTask. Without these overloads they bind to the synchronous ones, and nobody awaits
// them. An async lambda fits both Task and ValueTask: the overloads for Task have OverloadResolutionPriority, which
// needs C# 13. C# 12, the default of .NET 8, would find every async lambda ambiguous, so .NET 8 does not have these.

public static partial class Result
{
    /// <inheritdoc cref="M:Bogoware.Monads.Result.Execute(System.Func{System.Threading.Tasks.Task})"/>
    public static Task<Result<Unit>> Execute(Func<ValueTask> action)
        => Execute(async () => await action());

    /// <inheritdoc cref="M:Bogoware.Monads.Result.Execute``1(System.Func{System.Threading.Tasks.Task{``0}})"/>
    public static Task<Result<TValue>> Execute<TValue>(Func<ValueTask<TValue>> function)
        => Execute(async () => await function());
}

public readonly partial struct Result<TValue>
{
    /// <summary>
    /// In case of success returns the <paramref name="functor"/> result.
    /// </summary>
    public async Task<Result<TNewValue>> Map<TNewValue>(Func<ValueTask<TNewValue>> functor)
        => IsSuccess ? await functor() : FailureError;

    /// <summary>
    /// In case of success transform the original value by applying the <paramref name="functor"/>.
    /// </summary>
    public async Task<Result<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue>> functor)
        => IsSuccess ? await functor(_value!) : FailureError;

    /// <summary>
    /// In case of success runs the <paramref name="functor"/>.
    /// </summary>
    public Task<Result<Unit>> Map(Func<ValueTask> functor)
        => Map(async () => await functor());

    /// <summary>
    /// In case of success runs the <paramref name="functor"/> on the value.
    /// </summary>
    public Task<Result<Unit>> Map(Func<TValue, ValueTask> functor)
        => Map(async value => await functor(value));
}

public static partial class ResultMapExtensions
{
    /// <summary>
    /// In case of success returns the <paramref name="functor"/> result.
    /// </summary>
    public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(
        this Task<Result<TValue>> resultTask, Func<ValueTask<TNewValue>> functor)
        => await (await resultTask).Map(functor);

    /// <summary>
    /// In case of success transform the original value by applying the <paramref name="functor"/>.
    /// </summary>
    public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(
        this Task<Result<TValue>> resultTask, Func<TValue, ValueTask<TNewValue>> functor)
        => await (await resultTask).Map(functor);

    /// <summary>
    /// In case of success runs the <paramref name="functor"/>.
    /// </summary>
    public static async Task<Result<Unit>> Map<TValue>(this Task<Result<TValue>> resultTask, Func<ValueTask> functor)
        => await (await resultTask).Map(functor);

    /// <summary>
    /// In case of success runs the <paramref name="functor"/> on the value.
    /// </summary>
    public static async Task<Result<Unit>> Map<TValue>(
        this Task<Result<TValue>> resultTask, Func<TValue, ValueTask> functor)
        => await (await resultTask).Map(functor);
}

public static partial class ResultExecuteExtensions
{
    /// <summary>
    /// Runs the <paramref name="action"/>, on a success and on a failure, and returns the same result.
    /// </summary>
    public static async Task<Result<TValue>> Execute<TValue>(this Result<TValue> result, Func<ValueTask> action)
    {
        await action();
        return result;
    }

    /// <summary>
    /// Runs the <paramref name="action"/> on the result, a success or a failure, and returns the same result.
    /// </summary>
    public static async Task<Result<TValue>> Execute<TValue>(
        this Result<TValue> result, Func<Result<TValue>, ValueTask> action)
    {
        await action(result);
        return result;
    }

    /// <inheritdoc cref="M:Bogoware.Monads.ResultExecuteExtensions.Execute``1(Bogoware.Monads.Result{``0},System.Func{System.Threading.Tasks.ValueTask})"/>
    public static async Task<Result<TValue>> Execute<TValue>(
        this Task<Result<TValue>> resultTask, Func<ValueTask> action)
        => await (await resultTask).Execute(action);

    /// <inheritdoc cref="M:Bogoware.Monads.ResultExecuteExtensions.Execute``1(Bogoware.Monads.Result{``0},System.Func{Bogoware.Monads.Result{``0},System.Threading.Tasks.ValueTask})"/>
    public static async Task<Result<TValue>> Execute<TValue>(
        this Task<Result<TValue>> resultTask, Func<Result<TValue>, ValueTask> action)
        => await (await resultTask).Execute(action);
}
#endif
