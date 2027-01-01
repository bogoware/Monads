using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

public static class ResultMapErrorAsyncExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TValue>> MapError<TValue>(
        this Task<Result<TValue>> result, Error newError)
        => (await result).MapError(newError);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TValue>> MapError<TValue>(
        this Task<Result<TValue>> result, Func<Error> functor)
        => (await result).MapError(functor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TValue>> MapError<TValue>(
        this Task<Result<TValue>> result, Func<Task<Error>> functor)
        => await (await result).MapError(functor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TValue>> MapError<TValue>(
        this Task<Result<TValue>> result, Func<Error, Error> functor)
        => (await result).MapError(functor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Result<TValue>> MapError<TValue>(
        this Task<Result<TValue>> result,
        Func<Error, Task<Error>> functor)
        => await (await result).MapError(functor);

    /// <summary>
    /// The name that <c>MapError</c> had in version 11. It stays as an error because without it the call would bind to
    /// the <c>Map</c> of the value, and a success would become a success that contains an error.
    /// </summary>
    [Obsolete(RENAMED, error: true)]
    public static Task<Result<TValue>> Map<TValue>(this Task<Result<TValue>> result, Func<Error> functor)
        => result.MapError(functor);

    /// <inheritdoc cref="Map{TValue}(Task{Result{TValue}},Func{Error})"/>
    [Obsolete(RENAMED, error: true)]
    public static Task<Result<TValue>> Map<TValue>(this Task<Result<TValue>> result, Func<Task<Error>> functor)
        => result.MapError(functor);

    private const string RENAMED = "Use MapError: it is the new name of the Map that changes the error.";
}
