using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>The operations of a <see cref="Result{TValue}"/> on a task of it.</summary>
public static partial class ResultAsyncExtensions
{
    extension<TValue>(Task<Result<TValue>> resultTask)
    {
        /// <summary>Replaces the value of a success; a failure keeps its error.</summary>
        public async Task<Result<TNewValue>> Map<TNewValue>(TNewValue value) => (await resultTask).Map(value);

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        public async Task<Result<TNewValue>> Map<TNewValue>(Func<TNewValue> map)
            => (await resultTask).Map(map);

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TNewValue>> Map<TNewValue>(Func<Task<TNewValue>> map)
        {
            var result = await resultTask;
            return result.IsSuccess ? new(await map()) : new(result.FailureError);
        }

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        public async Task<Result<TNewValue>> Map<TNewValue>(Func<ValueTask<TNewValue>> map)
        {
            var result = await resultTask;
            return result.IsSuccess ? new(await map()) : new(result.FailureError);
        }

        /// <summary>
        /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<Unit>> Map(Action action)
            => (await resultTask).Map(action);

        /// <summary>
        /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its
        /// error.
        /// </summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<Unit>> Map(Func<Task> action)
        {
            var result = await resultTask;
            if (result.IsFailure) return result.FailureError;
            await action();
            return Result.Unit;
        }

        /// <summary>
        /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<Unit>> Map(Func<ValueTask> action)
        {
            var result = await resultTask;
            if (result.IsFailure) return result.FailureError;
            await action();
            return Result.Unit;
        }

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        public async Task<Result<TNewValue>> Map<TNewValue>(Func<TValue, TNewValue> map)
            => (await resultTask).Map(map);

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue>> map)
        {
            var result = await resultTask;
            return result.IsSuccess ? new(await map(result.SuccessValue)) : new(result.FailureError);
        }

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        public async Task<Result<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue>> map)
        {
            var result = await resultTask;
            return result.IsSuccess ? new(await map(result.SuccessValue)) : new(result.FailureError);
        }

        /// <summary>
        /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<Unit>> Map(Action<TValue> action)
            => (await resultTask).Map(action);

        /// <summary>
        /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its
        /// error.
        /// </summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<Unit>> Map(Func<TValue, Task> action)
        {
            var result = await resultTask;
            if (result.IsFailure) return result.FailureError;
            await action(result.SuccessValue);
            return Result.Unit;
        }

        /// <summary>
        /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<Unit>> Map(Func<TValue, ValueTask> action)
        {
            var result = await resultTask;
            if (result.IsFailure) return result.FailureError;
            await action(result.SuccessValue);
            return Result.Unit;
        }

        /// <summary>Drops the value of a success, and keeps the error of a failure.</summary>
        public async Task<Result<Unit>> MapToUnit() => (await resultTask).MapToUnit();

        /// <summary>
        /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<TNewValue>> Bind<TNewValue>(Result<TNewValue> next) => (await resultTask).Bind(next);

        /// <summary>
        /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<TNewValue>> Bind<TNewValue>(Func<Result<TNewValue>> map) => (await resultTask).Bind(map);

        /// <summary>
        /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<TNewValue>> Bind<TNewValue>(Func<Task<Result<TNewValue>>> map)
        {
            var result = await resultTask;
            return result.IsSuccess ? await map() : new(result.FailureError);
        }

        /// <summary>
        /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<TNewValue>> Bind<TNewValue>(Func<TValue, Result<TNewValue>> map) => (await resultTask).Bind(map);

        /// <summary>
        /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its
        /// error.
        /// </summary>
        public async Task<Result<TNewValue>> Bind<TNewValue>(Func<TValue, Task<Result<TNewValue>>> map)
        {
            var result = await resultTask;
            return result.IsSuccess ? await map(result.SuccessValue) : new(result.FailureError);
        }

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError(Error error) => (await resultTask).MapError(error);

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError(Func<Error> map) => (await resultTask).MapError(map);

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError(Func<Task<Error>> map)
        {
            var result = await resultTask;
            return result.IsSuccess ? result : new(await map());
        }

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError<TError>(Func<Task<TError>> map) where TError : Error
        {
            var result = await resultTask;
            return result.IsSuccess ? result : new(await map());
        }

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError(Func<Error, Error> map) => (await resultTask).MapError(map);

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError(Func<Error, Task<Error>> map)
        {
            var result = await resultTask;
            return result.IsSuccess ? result : new(await map(result.FailureError));
        }

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError<TError>(Func<Error, Task<TError>> map) where TError : Error
        {
            var result = await resultTask;
            return result.IsSuccess ? result : new(await map(result.FailureError));
        }

        /// <summary>
        /// The name that <c>MapError</c> had in version 11. It stays as an error because without it the call would bind to
        /// the <c>Map</c> of the value, and a success would become a success that contains an error.
        /// </summary>
        [Obsolete(RENAMED, error: true), EditorBrowsable(EditorBrowsableState.Never)]
        public Task<Result<TValue>> Map(Func<Error> map) => resultTask.MapError(map);

        /// <summary>The name that <c>MapError</c> had in version 11.</summary>
        [Obsolete(RENAMED, error: true), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(1)]
        public Task<Result<TValue>> Map(Func<Task<Error>> map) => resultTask.MapError(map);
    }

    private const string RENAMED = "Use MapError: it is the new name of the Map that changes the error.";
}
