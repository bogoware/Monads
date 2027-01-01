using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>The operations of a <see cref="Result{TValue}"/> whose functions do not take its value.</summary>
public static partial class ResultExtensions
{
    extension<TValue>(Result<TValue> result)
    {
        /// <summary>Replaces the value of a success; a failure keeps its error.</summary>
        public Result<TNewValue> Map<TNewValue>(TNewValue value) => result.IsSuccess ? new(value) : new(result.FailureError);

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        public Result<TNewValue> Map<TNewValue>(Func<TNewValue> map)
            => result.IsSuccess ? new(map()) : new(result.FailureError);

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TNewValue>> Map<TNewValue>(Func<Task<TNewValue>> map)
            => result.IsSuccess ? new(await map()) : new(result.FailureError);

        /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
        public async Task<Result<TNewValue>> Map<TNewValue>(Func<ValueTask<TNewValue>> map)
            => result.IsSuccess ? new(await map()) : new(result.FailureError);

        /// <summary>
        /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its
        /// error.
        /// </summary>
        public Result<Unit> Map(Action action)
        {
            if (result.IsFailure) return result.FailureError;
            action();
            return Result.Unit;
        }

        /// <summary>
        /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its
        /// error.
        /// </summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<Unit>> Map(Func<Task> action)
        {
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
            if (result.IsFailure) return result.FailureError;
            await action();
            return Result.Unit;
        }

        /// <summary>Drops the value of a success, and keeps the error of a failure.</summary>
        public Result<Unit> MapToUnit() => result.IsSuccess ? Result.Unit : new(result.FailureError);

        /// <summary>
        /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its
        /// error.
        /// </summary>
        public Result<TNewValue> Bind<TNewValue>(Result<TNewValue> next) => result.IsSuccess ? next : new(result.FailureError);

        /// <summary>
        /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its
        /// error.
        /// </summary>
        public Result<TNewValue> Bind<TNewValue>(Func<Result<TNewValue>> map)
            => result.IsSuccess ? map() : new(result.FailureError);

        /// <summary>
        /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its
        /// error.
        /// </summary>
        public Task<Result<TNewValue>> Bind<TNewValue>(Func<Task<Result<TNewValue>>> map)
            => result.IsSuccess ? map() : Task.FromResult(new Result<TNewValue>(result.FailureError));

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public Result<TValue> MapError(Error error) => result.IsSuccess ? result : new(error);

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public Result<TValue> MapError(Func<Error> map) => result.IsSuccess ? result : new(map());

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError(Func<Task<Error>> map)
            => result.IsSuccess ? result : new(await map());

        /// <summary>Changes the error of a failure; a success does not change.</summary>
        public async Task<Result<TValue>> MapError<TError>(Func<Task<TError>> map) where TError : Error
            => result.IsSuccess ? result : new(await map());

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public Result<TValue> Ensure(Func<TValue, bool> predicate, Func<Error> error)
            => result.IsFailure || predicate(result.SuccessValue) ? result : new(error());

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure<TError>(Func<TValue, bool> predicate, Func<Task<TError>> error) where TError : Error
            => result.IsFailure || predicate(result.SuccessValue) ? result : new(await error());

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure(Func<TValue, Task<bool>> predicate, Func<Error> error)
            => result.IsFailure || await predicate(result.SuccessValue) ? result : new(error());

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure<TError>(Func<TValue, Task<bool>> predicate, Func<Task<TError>> error) where TError : Error
            => result.IsFailure || await predicate(result.SuccessValue) ? result : new(await error());

        /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
        public Result<TValue> RecoverWith(TValue value) => result.IsSuccess ? result : new(value);

        /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
        public Result<TValue> RecoverWith(Func<TValue> value) => result.IsSuccess ? result : new(value());

        /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
        public async Task<Result<TValue>> RecoverWith(Func<Task<TValue>> value)
            => result.IsSuccess ? result : new(await value());

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public TResult Match<TResult>(Func<TValue, TResult> success, Func<TResult> failure)
            => result.IsSuccess ? success(result.SuccessValue) : failure();

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<Task<TResult>> failure)
            => result.IsSuccess ? Task.FromResult(success(result.SuccessValue)) : failure();

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<TResult> failure)
            => result.IsSuccess ? success(result.SuccessValue) : Task.FromResult(failure());

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Task<TResult>> failure)
            => result.IsSuccess ? success(result.SuccessValue) : failure();

        /// <summary>Returns the value of a success, or the default one on a failure.</summary>
        public TValue GetValue(TValue defaultValue)
        {
            if (defaultValue is null) throw new ArgumentNullException(nameof(defaultValue));
            return result.IsSuccess ? result.SuccessValue : defaultValue;
        }

        /// <summary>Returns the value of a success, or the default one on a failure.</summary>
        public TValue GetValue(Func<TValue> defaultValue)
        {
            ArgumentNullException.ThrowIfNull(defaultValue);
            return result.IsSuccess ? result.SuccessValue : defaultValue();
        }

        /// <summary>Returns the value of a success, or the default one on a failure.</summary>
        public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
        {
            ArgumentNullException.ThrowIfNull(defaultValue);
            return result.IsSuccess ? result.SuccessValue : await defaultValue();
        }

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        public Result<TValue> OnSuccess(Action action)
        {
            if (result.IsSuccess) action();
            return result;
        }

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnSuccess(Func<Task> action)
        {
            if (result.IsSuccess) await action();
            return result;
        }

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnSuccess(Func<ValueTask> action)
        {
            if (result.IsSuccess) await action();
            return result;
        }

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        public Result<TValue> OnFailure(Action action)
        {
            if (result.IsFailure) action();
            return result;
        }

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnFailure(Func<Task> action)
        {
            if (result.IsFailure) await action();
            return result;
        }

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnFailure(Func<ValueTask> action)
        {
            if (result.IsFailure) await action();
            return result;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        public Result<TValue> OnEither(Action action)
        {
            action();
            return result;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnEither(Func<Task> action)
        {
            await action();
            return result;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnEither(Func<ValueTask> action)
        {
            await action();
            return result;
        }

        /// <summary>
        /// Throws a <see cref="ResultFailedException"/> on a failure. The exception of a <see
        /// cref="RuntimeError"/> is its inner exception.
        /// </summary>
        public void ThrowIfFailure()
        {
            if (result.IsFailure) throw new ResultFailedException(result.FailureError);
        }
    }
}
