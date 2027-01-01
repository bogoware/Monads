using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>The operations of a <see cref="Result{TValue}"/> on a task of it.</summary>
public static partial class ResultAsyncExtensions
{
    extension<TValue>(Task<Result<TValue>> resultTask)
    {
        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure(Func<TValue, bool> predicate, Error error)
            => (await resultTask).Ensure(predicate, error);

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure(Func<TValue, bool> predicate, Func<Error> error)
            => (await resultTask).Ensure(predicate, error);

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure<TError>(Func<TValue, bool> predicate, Func<Task<TError>> error) where TError : Error
        {
            var result = await resultTask;
            return result.IsFailure || predicate(result.SuccessValue) ? result : new(await error());
        }

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure(Func<TValue, bool> predicate, Func<TValue, Error> error)
            => (await resultTask).Ensure(predicate, error);

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure<TError>(Func<TValue, bool> predicate, Func<TValue, Task<TError>> error) where TError : Error
        {
            var result = await resultTask;
            return result.IsFailure || predicate(result.SuccessValue) ? result : new(await error(result.SuccessValue));
        }

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure(Func<TValue, Task<bool>> predicate, Error error)
        {
            var result = await resultTask;
            return result.IsFailure || await predicate(result.SuccessValue) ? result : new(error);
        }

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure(Func<TValue, Task<bool>> predicate, Func<Error> error)
        {
            var result = await resultTask;
            return result.IsFailure || await predicate(result.SuccessValue) ? result : new(error());
        }

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure<TError>(Func<TValue, Task<bool>> predicate, Func<Task<TError>> error) where TError : Error
        {
            var result = await resultTask;
            return result.IsFailure || await predicate(result.SuccessValue) ? result : new(await error());
        }

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure(Func<TValue, Task<bool>> predicate, Func<TValue, Error> error)
        {
            var result = await resultTask;
            return result.IsFailure || await predicate(result.SuccessValue) ? result : new(error(result.SuccessValue));
        }

        /// <summary>
        /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error
        /// is created only then.
        /// </summary>
        public async Task<Result<TValue>> Ensure<TError>(Func<TValue, Task<bool>> predicate, Func<TValue, Task<TError>> error) where TError : Error
        {
            var result = await resultTask;
            return result.IsFailure || await predicate(result.SuccessValue) ? result : new(await error(result.SuccessValue));
        }

        /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
        public async Task<Result<TValue>> RecoverWith(TValue value) => (await resultTask).RecoverWith(value);

        /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
        public async Task<Result<TValue>> RecoverWith(Func<TValue> value) => (await resultTask).RecoverWith(value);

        /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
        public async Task<Result<TValue>> RecoverWith(Func<Task<TValue>> value)
        {
            var result = await resultTask;
            return result.IsSuccess ? result : new(await value());
        }

        /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
        public async Task<Result<TValue>> RecoverWith(Func<Error, TValue> value) => (await resultTask).RecoverWith(value);

        /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
        public async Task<Result<TValue>> RecoverWith(Func<Error, Task<TValue>> value)
        {
            var result = await resultTask;
            return result.IsSuccess ? result : new(await value(result.FailureError));
        }

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, TResult> success, TResult failure)
            => (await resultTask).Match(success, failure);

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<TResult> failure)
            => (await resultTask).Match(success, failure);

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<Task<TResult>> failure)
        {
            var result = await resultTask;
            return result.IsSuccess ? success(result.SuccessValue) : await failure();
        }

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<Error, TResult> failure)
            => (await resultTask).Match(success, failure);

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<Error, Task<TResult>> failure)
        {
            var result = await resultTask;
            return result.IsSuccess ? success(result.SuccessValue) : await failure(result.FailureError);
        }

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, TResult failure)
        {
            var result = await resultTask;
            return result.IsSuccess ? await success(result.SuccessValue) : failure;
        }

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<TResult> failure)
        {
            var result = await resultTask;
            return result.IsSuccess ? await success(result.SuccessValue) : failure();
        }

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Task<TResult>> failure)
        {
            var result = await resultTask;
            return result.IsSuccess ? await success(result.SuccessValue) : await failure();
        }

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Error, TResult> failure)
        {
            var result = await resultTask;
            return result.IsSuccess ? await success(result.SuccessValue) : failure(result.FailureError);
        }

        /// <summary>
        /// Gives the result of the first function on the value of a success, or the second argument on a
        /// failure.
        /// </summary>
        public async Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Error, Task<TResult>> failure)
        {
            var result = await resultTask;
            return result.IsSuccess ? await success(result.SuccessValue) : await failure(result.FailureError);
        }

        /// <summary>Returns the value of a success, or the default one on a failure.</summary>
        public async Task<TValue> GetValue(TValue defaultValue)
            => (await resultTask).GetValue(defaultValue);

        /// <summary>Returns the value of a success, or the default one on a failure.</summary>
        public async Task<TValue> GetValue(Func<TValue> defaultValue)
            => (await resultTask).GetValue(defaultValue);

        /// <summary>Returns the value of a success, or the default one on a failure.</summary>
        public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
        {
            ArgumentNullException.ThrowIfNull(defaultValue);
            var result = await resultTask;
            return result.IsSuccess ? result.SuccessValue : await defaultValue();
        }

        /// <summary>Returns the value of a success, otherwise throws a <see cref="ResultFailedException"/>. Prefer <c>Match</c> or <c>GetValue</c>, which say what happens on a failure.</summary>
        public async Task<TValue> GetValueOrThrow() => (await resultTask).GetValueOrThrow();

        /// <summary>Returns the error of a failure, otherwise throws a <see cref="ResultSuccessException"/>. Prefer <c>Match</c>, which says what happens on a success.</summary>
        public async Task<Error> GetErrorOrThrow() => (await resultTask).GetErrorOrThrow();

        /// <summary>Tells if it is a success and its value satisfies the predicate.</summary>
        public async Task<bool> Satisfy(Func<TValue, bool> predicate) => (await resultTask).Satisfy(predicate);

        /// <summary>Tells if it is a success and its value satisfies the predicate.</summary>
        public async Task<bool> Satisfy(Func<TValue, Task<bool>> predicate)
        {
            var result = await resultTask;
            return result.IsSuccess && await predicate(result.SuccessValue);
        }

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnSuccess(Action action)
            => (await resultTask).OnSuccess(action);

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnSuccess(Func<Task> action)
        {
            var result = await resultTask;
            if (result.IsSuccess) await action();
            return result;
        }

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnSuccess(Func<ValueTask> action)
        {
            var result = await resultTask;
            if (result.IsSuccess) await action();
            return result;
        }

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnSuccess(Action<TValue> action)
            => (await resultTask).OnSuccess(action);

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnSuccess(Func<TValue, Task> action)
        {
            var result = await resultTask;
            if (result.IsSuccess) await action(result.SuccessValue);
            return result;
        }

        /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnSuccess(Func<TValue, ValueTask> action)
        {
            var result = await resultTask;
            if (result.IsSuccess) await action(result.SuccessValue);
            return result;
        }

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnFailure(Action action)
            => (await resultTask).OnFailure(action);

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnFailure(Func<Task> action)
        {
            var result = await resultTask;
            if (result.IsFailure) await action();
            return result;
        }

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnFailure(Func<ValueTask> action)
        {
            var result = await resultTask;
            if (result.IsFailure) await action();
            return result;
        }

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnFailure(Action<Error> action)
            => (await resultTask).OnFailure(action);

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnFailure(Func<Error, Task> action)
        {
            var result = await resultTask;
            if (result.IsFailure) await action(result.FailureError);
            return result;
        }

        /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnFailure(Func<Error, ValueTask> action)
        {
            var result = await resultTask;
            if (result.IsFailure) await action(result.FailureError);
            return result;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnEither(Action action)
            => (await resultTask).OnEither(action);

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnEither(Func<Task> action)
        {
            var result = await resultTask;
            await action();
            return result;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnEither(Func<ValueTask> action)
        {
            var result = await resultTask;
            await action();
            return result;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnEither(Action<Result<TValue>> action)
            => (await resultTask).OnEither(action);

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Result<TValue>> OnEither(Func<Result<TValue>, Task> action)
        {
            var result = await resultTask;
            await action(result);
            return result;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
        public async Task<Result<TValue>> OnEither(Func<Result<TValue>, ValueTask> action)
        {
            var result = await resultTask;
            await action(result);
            return result;
        }

        /// <summary>
        /// Throws a <see cref="ResultFailedException"/> on a failure. The exception of a <see
        /// cref="RuntimeError"/> is its inner exception.
        /// </summary>
        public async Task ThrowIfFailure() => (await resultTask).ThrowIfFailure();
    }
}
