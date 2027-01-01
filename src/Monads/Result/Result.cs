using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Bogoware.Monads;

/// <summary>Creates a <see cref="Result{T}"/>, and runs code that can throw.</summary>
public static partial class Result
{
    /// <summary>The success of an operation that returns nothing.</summary>
    public static Result<Unit> Unit { get; } = new(Monads.Unit.Instance);

    /// <summary>
    /// The error of <c>default(Result&lt;TValue&gt;)</c>, a failure that nobody gave an error to.
    /// </summary>
    internal static Error UninitializedError { get; } = new LogicError("The Result is not initialized");

    /// <summary>
    /// Initializes a new successful instance of the <see cref="Result{TValue}"/> with the given <paramref name="value"/>.
    /// </summary>
    public static Result<TValue> Success<TValue>(TValue value) => new(value);

    /// <summary>
    /// Initializes a new failed instance of the <see cref="Result{TValue}"/> with a <see cref="LogicError"/>
    /// with the message <paramref name="errorMessage"/>.
    /// </summary>
    public static Result<TValue> Failure<TValue>(string errorMessage) => new(new LogicError(errorMessage));

    /// <summary>
    /// Initializes a new failed instance of the <see cref="Result{TValue}"/> with the given <paramref name="error"/>.
    /// </summary>
    public static Result<TValue> Failure<TValue>(Error error) => new(error);

    /// <summary>
    ///  If the <paramref name="condition"/> is <c>true</c> then initializes a new successful instance
    /// of <see cref="Result{Unit}"/>, otherwise return a failed instance of <see cref="Result{Unit}"/>
    /// with the given <paramref name="error"/>.
    /// </summary>
    public static Result<Unit> Ensure(bool condition, Func<Error> error) => condition ? Unit : error();

    /// <summary>
    ///  If the <paramref name="predicate"/> evaluates to <c>true</c> then initializes a new successful instance
    /// of <see cref="Result{Unit}"/>, otherwise return a failed instance of <see cref="Result{Unit}"/>
    /// with the given <paramref name="error"/>.
    /// </summary>
    public static Result<Unit> Ensure(Func<bool> predicate, Func<Error> error) => predicate() ? Unit : error();

    /// <summary>
    ///  If the <paramref name="predicate"/> evaluates to <c>true</c> then initializes a new successful instance
    /// of <see cref="Result{Unit}"/>, otherwise return a failed instance of <see cref="Result{Unit}"/>
    /// with the given <paramref name="error"/>.
    /// </summary>
    public static async Task<Result<Unit>> Ensure(Func<Task<bool>> predicate, Func<Error> error) =>
        await predicate() ? Unit : error();

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{TValue}"/> with the value returned by <paramref name="result"/>.
    /// </summary>
    public static Result<TValue> Bind<TValue>(Func<Result<TValue>> result) => result();

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{TValue}"/> with the value returned by <paramref name="result"/>.
    /// </summary>
    public static Task<Result<TValue>> Bind<TValue>(Func<Task<Result<TValue>>> result) => result();

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{TValue}"/> with the value.
    /// </summary>
    public static Result<T> From<T>(T value)
    {
        if (value is Error error) return Result.Failure<T>(error);
        return Result.Success(value);
    } 

    /// <summary>
    /// Runs the action, and turns an exception into a failure with a <see cref="RuntimeError"/>.
    /// </summary>
    /// <param name="action">The action to run.</param>
    /// <param name="cancellationToken">A token whose cancellation is not a failure: when it is cancelled, the
    /// <see cref="OperationCanceledException"/> is thrown.</param>
    public static Result<Unit> Try(Action action, CancellationToken cancellationToken = default)
    {
        try
        {
            action();
            return Unit;
        }
        catch (Exception exception) when (!IsCancellation(exception, cancellationToken))
        {
            return new RuntimeError(exception);
        }
    }

    /// <summary>
    /// Runs the action, and turns an exception into a failure with a <see cref="RuntimeError"/>.
    /// </summary>
    /// <param name="action">The action to run.</param>
    /// <param name="cancellationToken">A token whose cancellation is not a failure: when it is cancelled, the
    /// <see cref="OperationCanceledException"/> is thrown.</param>
    [OverloadResolutionPriority(1)]
    public static async Task<Result<Unit>> Try(Func<Task> action, CancellationToken cancellationToken = default)
    {
        try
        {
            await action();
            return Unit;
        }
        catch (Exception exception) when (!IsCancellation(exception, cancellationToken))
        {
            return new RuntimeError(exception);
        }
    }

    /// <summary>
    /// Runs the action, and turns an exception into a failure with a <see cref="RuntimeError"/>.
    /// </summary>
    /// <param name="action">The action to run.</param>
    /// <param name="cancellationToken">A token whose cancellation is not a failure: when it is cancelled, the
    /// <see cref="OperationCanceledException"/> is thrown.</param>
    public static async Task<Result<Unit>> Try(Func<ValueTask> action, CancellationToken cancellationToken = default)
    {
        try
        {
            await action();
            return Unit;
        }
        catch (Exception exception) when (!IsCancellation(exception, cancellationToken))
        {
            return new RuntimeError(exception);
        }
    }

    /// <summary>
    /// Runs the function, and turns an exception into a failure with a <see cref="RuntimeError"/>.
    /// </summary>
    /// <param name="function">The function to run. A <c>null</c> result is a failure.</param>
    /// <param name="cancellationToken">A token whose cancellation is not a failure: when it is cancelled, the
    /// <see cref="OperationCanceledException"/> is thrown.</param>
    public static Result<TValue> Try<TValue>(Func<TValue> function, CancellationToken cancellationToken = default)
    {
        try
        {
            return new(function());
        }
        catch (Exception exception) when (!IsCancellation(exception, cancellationToken))
        {
            return new RuntimeError(exception);
        }
    }

    /// <summary>
    /// Runs the function, and turns an exception into a failure with a <see cref="RuntimeError"/>.
    /// </summary>
    /// <param name="function">The function to run. A <c>null</c> result is a failure.</param>
    /// <param name="cancellationToken">A token whose cancellation is not a failure: when it is cancelled, the
    /// <see cref="OperationCanceledException"/> is thrown.</param>
    [OverloadResolutionPriority(1)]
    public static async Task<Result<TValue>> Try<TValue>(Func<Task<TValue>> function, CancellationToken cancellationToken = default)
    {
        try
        {
            return new(await function());
        }
        catch (Exception exception) when (!IsCancellation(exception, cancellationToken))
        {
            return new RuntimeError(exception);
        }
    }

    /// <summary>
    /// Runs the function, and turns an exception into a failure with a <see cref="RuntimeError"/>.
    /// </summary>
    /// <param name="function">The function to run. A <c>null</c> result is a failure.</param>
    /// <param name="cancellationToken">A token whose cancellation is not a failure: when it is cancelled, the
    /// <see cref="OperationCanceledException"/> is thrown.</param>
    public static async Task<Result<TValue>> Try<TValue>(Func<ValueTask<TValue>> function, CancellationToken cancellationToken = default)
    {
        try
        {
            return new(await function());
        }
        catch (Exception exception) when (!IsCancellation(exception, cancellationToken))
        {
            return new RuntimeError(exception);
        }
    }

    private static bool IsCancellation(Exception exception, CancellationToken cancellationToken)
        => exception is OperationCanceledException && cancellationToken.IsCancellationRequested;
}

/// <summary>
/// Represents the result of an operation that may fail.
/// </summary>
/// <typeparam name="TValue"></typeparam>
/// <remarks>A <see cref="Result{TValue}"/> whose value is an <see cref="Error"/> is not supported: nothing tells its two cases apart.</remarks>
[Union]
[JsonConverter(typeof(ResultJsonConverter))]
public readonly partial struct Result<TValue> : IResult, IEquatable<Result<TValue>>, Result<TValue>.IUnionMembers
{
    private readonly TValue? _value;

    // SuccessMarker.Instance on a success, null on default(Result<TValue>), which is a failure
    private readonly Error? _error;

    /// <summary>The value, meaningful only on a success.</summary>
    internal TValue SuccessValue => _value!;

    /// <summary>
    /// The error of a failure, never <c>null</c>. Meaningful only when <see cref="IsFailure"/> is <c>true</c>.
    /// </summary>
    internal Error FailureError => _error ?? Result.UninitializedError;

    /// <summary>
    /// Initializes a successful instance of the <see cref="Result{TValue}"/> with the given <paramref name="value"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <c>null</c>: an optional success is a <c>Result&lt;Maybe&lt;T&gt;&gt;</c>.</exception>
    public Result(TValue value)
    {
        if (value is null) throw new ArgumentNullException(nameof(value));
        (_value, _error) = (value, SuccessMarker.Instance);
    }

    /// <summary>
    /// Initializes a failed instance of the <see cref="Result{TValue}"/> with the given <paramref name="error"/>.
    /// </summary>
    /// <param name="error"></param>
    /// <exception cref="ArgumentNullException">The error is <c>null</c>.</exception>
    public Result(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        _error = error;
    }

    /// <summary>Copies a result.</summary>
    public Result(Result<TValue> result) =>
        (_value, _error) = (result._value, result._error);

    /// <summary>
    /// Is <c>true</c> if the <see cref="Result{TValue}"/> is successful, otherwise <c>false</c>.
    /// </summary>
    public bool IsSuccess => ReferenceEquals(_error, SuccessMarker.Instance);

    /// <summary>
    /// Is <c>true</c> if the <see cref="Result{TValue}"/> is failed, otherwise <c>false</c>.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>Turns a value into a success. A <c>null</c> throws an <see cref="ArgumentNullException"/>.</summary>
    public static implicit operator Result<TValue>(TValue value) => new(value);
    /// <summary>Turns an error into a failure.</summary>
    public static implicit operator Result<TValue>(Error error) => new(error);

    /// <summary>
    /// Returns the value of a success, otherwise throws a <see cref="ResultFailedException"/>.
    /// This method is unsafe: prefer a <c>switch</c>, <c>Match</c> or <c>GetValue</c>, which say what happens on a failure.
    /// </summary>
    /// <exception cref="ResultFailedException">The result is a failure.</exception>
    public TValue GetValueOrThrow() => IsSuccess ? _value! : throw new ResultFailedException(FailureError);

    /// <summary>
    /// Returns the error of a failure, otherwise throws a <see cref="ResultSuccessException"/>.
    /// This method is unsafe: prefer a <c>switch</c> or <c>Match</c>, which say what happens on a success.
    /// </summary>
    /// <exception cref="ResultSuccessException">The result is a success.</exception>
    public Error GetErrorOrThrow() => IsFailure ? FailureError : throw new ResultSuccessException();

    /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
    public Result<TNewValue> Map<TNewValue>(Func<TValue, TNewValue> map)
        => IsSuccess ? new(map(_value!)) : new(FailureError);

    /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Result<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue>> map)
        => IsSuccess ? new(await map(_value!)) : new(FailureError);

    /// <summary>Maps the value of a success to a new one; a failure keeps its error.</summary>
    public async Task<Result<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue>> map)
        => IsSuccess ? new(await map(_value!)) : new(FailureError);

    /// <summary>
    /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its error.
    /// </summary>
    public Result<Unit> Map(Action<TValue> action)
    {
        if (IsFailure) return FailureError;
        action(_value!);
        return Result.Unit;
    }

    /// <summary>
    /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its error.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public async Task<Result<Unit>> Map(Func<TValue, Task> action)
    {
        if (IsFailure) return FailureError;
        await action(_value!);
        return Result.Unit;
    }

    /// <summary>
    /// Runs the action on a success, and returns a success of <see cref="Unit"/>; a failure keeps its error.
    /// </summary>
    public async Task<Result<Unit>> Map(Func<TValue, ValueTask> action)
    {
        if (IsFailure) return FailureError;
        await action(_value!);
        return Result.Unit;
    }

    /// <summary>
    /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its error.
    /// </summary>
    public Result<TNewValue> Bind<TNewValue>(Func<TValue, Result<TNewValue>> map)
        => IsSuccess ? map(_value!) : new(FailureError);

    /// <summary>
    /// Goes on with the operation that gives another <see cref="Result{TValue}"/>; a failure keeps its error.
    /// </summary>
    public Task<Result<TNewValue>> Bind<TNewValue>(Func<TValue, Task<Result<TNewValue>>> map)
        => IsSuccess ? map(_value!) : Task.FromResult(new Result<TNewValue>(FailureError));

    /// <summary>Changes the error of a failure; a success does not change.</summary>
    public Result<TValue> MapError(Func<Error, Error> map) => IsSuccess ? this : new(map(FailureError));

    /// <summary>Changes the error of a failure; a success does not change.</summary>
    public async Task<Result<TValue>> MapError(Func<Error, Task<Error>> map)
        => IsSuccess ? this : new(await map(FailureError));

    /// <summary>Changes the error of a failure; a success does not change.</summary>
    public async Task<Result<TValue>> MapError<TError>(Func<Error, Task<TError>> map) where TError : Error
        => IsSuccess ? this : new(await map(FailureError));

    /// <summary>
    /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
    /// created only then.
    /// </summary>
    public Result<TValue> Ensure(Func<TValue, bool> predicate, Error error)
        => IsFailure || predicate(_value!) ? this : new(error);

    /// <summary>
    /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
    /// created only then.
    /// </summary>
    public Result<TValue> Ensure(Func<TValue, bool> predicate, Func<TValue, Error> error)
        => IsFailure || predicate(_value!) ? this : new(error(_value!));

    /// <summary>
    /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
    /// created only then.
    /// </summary>
    public async Task<Result<TValue>> Ensure<TError>(Func<TValue, bool> predicate, Func<TValue, Task<TError>> error) where TError : Error
        => IsFailure || predicate(_value!) ? this : new(await error(_value!));

    /// <summary>
    /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
    /// created only then.
    /// </summary>
    public async Task<Result<TValue>> Ensure(Func<TValue, Task<bool>> predicate, Error error)
        => IsFailure || await predicate(_value!) ? this : new(error);

    /// <summary>
    /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
    /// created only then.
    /// </summary>
    public async Task<Result<TValue>> Ensure(Func<TValue, Task<bool>> predicate, Func<TValue, Error> error)
        => IsFailure || await predicate(_value!) ? this : new(error(_value!));

    /// <summary>
    /// Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
    /// created only then.
    /// </summary>
    public async Task<Result<TValue>> Ensure<TError>(Func<TValue, Task<bool>> predicate, Func<TValue, Task<TError>> error) where TError : Error
        => IsFailure || await predicate(_value!) ? this : new(await error(_value!));

    /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
    public Result<TValue> RecoverWith(Func<Error, TValue> value) => IsSuccess ? this : new(value(FailureError));

    /// <summary>Turns a failure into a success with the value; a success does not change.</summary>
    public async Task<Result<TValue>> RecoverWith(Func<Error, Task<TValue>> value)
        => IsSuccess ? this : new(await value(FailureError));

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public TResult Match<TResult>(Func<TValue, TResult> success, TResult failure)
        => IsSuccess ? success(_value!) : failure;

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public TResult Match<TResult>(Func<TValue, TResult> success, Func<Error, TResult> failure)
        => IsSuccess ? success(_value!) : failure(FailureError);

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<Error, Task<TResult>> failure)
        => IsSuccess ? Task.FromResult(success(_value!)) : failure(FailureError);

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, TResult failure)
        => IsSuccess ? success(_value!) : Task.FromResult(failure);

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Error, TResult> failure)
        => IsSuccess ? success(_value!) : Task.FromResult(failure(FailureError));

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Error, Task<TResult>> failure)
        => IsSuccess ? success(_value!) : failure(FailureError);

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public TResult Match<TResult>(Func<TValue, TResult> success, Func<TResult> failure)
        => IsSuccess ? success(_value!) : failure();

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<Task<TResult>> failure)
        => IsSuccess ? Task.FromResult(success(_value!)) : failure();

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<TResult> failure)
        => IsSuccess ? success(_value!) : Task.FromResult(failure());

    /// <summary>
    /// Gives the result of the first function on the value of a success, or the second argument on a failure.
    /// </summary>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Task<TResult>> failure)
        => IsSuccess ? success(_value!) : failure();

    /// <summary>Returns the value of a success, or the default one on a failure.</summary>
    public TValue GetValue(TValue defaultValue)
    {
        if (defaultValue is null) throw new ArgumentNullException(nameof(defaultValue));
        return IsSuccess ? _value! : defaultValue;
    }

    /// <summary>Returns the value of a success, or the default one on a failure.</summary>
    public TValue GetValue(Func<TValue> defaultValue)
    {
        ArgumentNullException.ThrowIfNull(defaultValue);
        return IsSuccess ? _value! : defaultValue();
    }

    /// <summary>Returns the value of a success, or the default one on a failure.</summary>
    public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
    {
        ArgumentNullException.ThrowIfNull(defaultValue);
        return IsSuccess ? _value! : await defaultValue();
    }

    /// <summary>Tells if it is a success and its value satisfies the predicate.</summary>
    public bool Satisfy(Func<TValue, bool> predicate) => IsSuccess && predicate(_value!);

    /// <summary>Tells if it is a success and its value satisfies the predicate.</summary>
    public Task<bool> Satisfy(Func<TValue, Task<bool>> predicate)
        => IsSuccess ? predicate(_value!) : Task.FromResult(false);

    /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
    public Result<TValue> OnSuccess(Action<TValue> action)
    {
        if (IsSuccess) action(_value!);
        return this;
    }

    /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Result<TValue>> OnSuccess(Func<TValue, Task> action)
    {
        if (IsSuccess) await action(_value!);
        return this;
    }

    /// <summary>Runs the action on a success, and returns the same <see cref="Result{TValue}"/>.</summary>
    public async Task<Result<TValue>> OnSuccess(Func<TValue, ValueTask> action)
    {
        if (IsSuccess) await action(_value!);
        return this;
    }

    /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
    public Result<TValue> OnFailure(Action<Error> action)
    {
        if (IsFailure) action(FailureError);
        return this;
    }

    /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Result<TValue>> OnFailure(Func<Error, Task> action)
    {
        if (IsFailure) await action(FailureError);
        return this;
    }

    /// <summary>Runs the action on a failure, and returns the same <see cref="Result{TValue}"/>.</summary>
    public async Task<Result<TValue>> OnFailure(Func<Error, ValueTask> action)
    {
        if (IsFailure) await action(FailureError);
        return this;
    }

    /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
    public Result<TValue> OnEither(Action<Result<TValue>> action)
    {
        action(this);
        return this;
    }

    /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Result<TValue>> OnEither(Func<Result<TValue>, Task> action)
    {
        await action(this);
        return this;
    }

    /// <summary>Runs the action in both cases, and returns the same <see cref="Result{TValue}"/>.</summary>
    public async Task<Result<TValue>> OnEither(Func<Result<TValue>, ValueTask> action)
    {
        await action(this);
        return this;
    }

    public bool Equals(Result<TValue> other)
        => IsSuccess == other.IsSuccess
           && EqualityComparer<TValue?>.Default.Equals(_value, other._value)
           && EqualityComparer<Error?>.Default.Equals(_error, other._error);

    public override bool Equals(object? obj) => obj is Result<TValue> other && Equals(other);

    public override int GetHashCode() => IsSuccess ? HashCode.Combine(_value) : HashCode.Combine(_error);

    public static bool operator ==(Result<TValue> left, Result<TValue> right) => left.Equals(right);

    public static bool operator !=(Result<TValue> left, Result<TValue> right) => !left.Equals(right);

    public override string ToString()
    {
        if (IsSuccess) return $"Success({_value})";

        var typeName = typeof(TValue).GetFriendlyTypeName();
        // default(Result<TValue>) is a failure without an error
        return _error is null ? $"Uninitialized<{typeName}>()" : $"Failure<{typeName}>({_error.Message})";
    }
}
