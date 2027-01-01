using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>The operations of a <see cref="Maybe{T}"/> on a task of it.</summary>
public static partial class MaybeAsyncExtensions
{
    extension<TValue>(Task<Maybe<TValue>> maybeTask)
    {
        /// <summary>Goes on with the operation that gives another <see cref="Maybe{T}"/>, if there is a value.</summary>
        public async Task<Maybe<TNewValue>> Bind<TNewValue>(Func<Maybe<TNewValue>> map) => (await maybeTask).Bind(map);

        /// <summary>Goes on with the operation that gives another <see cref="Maybe{T}"/>, if there is a value.</summary>
        public async Task<Maybe<TNewValue>> Bind<TNewValue>(Func<TValue, Maybe<TNewValue>> map) => (await maybeTask).Bind(map);

        /// <summary>Goes on with the operation that gives another <see cref="Maybe{T}"/>, if there is a value.</summary>
        public async Task<Maybe<TNewValue>> Bind<TNewValue>(Func<Task<Maybe<TNewValue>>> map)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? await map() : default;
        }

        /// <summary>Goes on with the operation that gives another <see cref="Maybe{T}"/>, if there is a value.</summary>
        public async Task<Maybe<TNewValue>> Bind<TNewValue>(Func<TValue, Task<Maybe<TNewValue>>> map)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? await map(maybe.SomeValue) : default;
        }

        /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
        public async Task<TResult> Match<TResult>(Func<TValue, TResult> value, TResult none)
            => (await maybeTask).Match(value, none);

        /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
        public async Task<TResult> Match<TResult>(Func<TValue, TResult> value, Func<TResult> none)
            => (await maybeTask).Match(value, none);

        /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
        public async Task<TResult> Match<TResult>(Func<TValue, TResult> value, Func<Task<TResult>> none)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? value(maybe.SomeValue) : await none();
        }

        /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
        public async Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, TResult none)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? await value(maybe.SomeValue) : none;
        }

        /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
        public async Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, Func<TResult> none)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? await value(maybe.SomeValue) : none();
        }

        /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
        public async Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, Func<Task<TResult>> none)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? await value(maybe.SomeValue) : await none();
        }

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnSome(Action action)
            => (await maybeTask).OnSome(action);

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TValue>> OnSome(Func<Task> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsSome) await action();
            return maybe;
        }

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnSome(Func<ValueTask> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsSome) await action();
            return maybe;
        }

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnSome(Action<TValue> action)
            => (await maybeTask).OnSome(action);

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TValue>> OnSome(Func<TValue, Task> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsSome) await action(maybe.SomeValue);
            return maybe;
        }

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnSome(Func<TValue, ValueTask> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsSome) await action(maybe.SomeValue);
            return maybe;
        }

        /// <summary>Runs the action if there is no value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnNone(Action action)
            => (await maybeTask).OnNone(action);

        /// <summary>Runs the action if there is no value, and returns the same <see cref="Maybe{T}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TValue>> OnNone(Func<Task> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsNone) await action();
            return maybe;
        }

        /// <summary>Runs the action if there is no value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnNone(Func<ValueTask> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsNone) await action();
            return maybe;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnEither(Action action)
            => (await maybeTask).OnEither(action);

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TValue>> OnEither(Func<Task> action)
        {
            var maybe = await maybeTask;
            await action();
            return maybe;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnEither(Func<ValueTask> action)
        {
            var maybe = await maybeTask;
            await action();
            return maybe;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnEither(Action<Maybe<TValue>> action)
            => (await maybeTask).OnEither(action);

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TValue>> OnEither(Func<Maybe<TValue>, Task> action)
        {
            var maybe = await maybeTask;
            await action(maybe);
            return maybe;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnEither(Func<Maybe<TValue>, ValueTask> action)
        {
            var maybe = await maybeTask;
            await action(maybe);
            return maybe;
        }

        /// <summary>Returns the value, or the default one if there is none.</summary>
        public async Task<TValue> GetValue(TValue defaultValue)
            => (await maybeTask).GetValue(defaultValue);

        /// <summary>Returns the value, or the default one if there is none.</summary>
        public async Task<TValue> GetValue(Func<TValue> defaultValue)
            => (await maybeTask).GetValue(defaultValue);

        /// <summary>Returns the value, or the default one if there is none.</summary>
        public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
        {
            ArgumentNullException.ThrowIfNull(defaultValue);
            var maybe = await maybeTask;
            return maybe.IsSome ? maybe.SomeValue : await defaultValue();
        }

        /// <summary>Returns the value, otherwise throws a <see cref="MaybeNoneException"/>. Prefer <c>Match</c> or <c>GetValue</c>, which say what happens on a <c>None</c>.</summary>
        public async Task<TValue> GetValueOrThrow() => (await maybeTask).GetValueOrThrow();

        /// <summary>Tells if there is a value and it satisfies the predicate.</summary>
        public async Task<bool> Satisfy(Func<TValue, bool> predicate) => (await maybeTask).Satisfy(predicate);

        /// <summary>Tells if there is a value and it satisfies the predicate.</summary>
        public async Task<bool> Satisfy(Func<TValue, Task<bool>> predicate)
        {
            var maybe = await maybeTask;
            return maybe.IsSome && await predicate(maybe.SomeValue);
        }

        /// <summary>Gives a default value to a <c>None</c>; a <c>Some</c> does not change.</summary>
        public async Task<Maybe<TValue>> WithDefault(TValue value) => (await maybeTask).WithDefault(value);

        /// <summary>Gives a default value to a <c>None</c>; a <c>Some</c> does not change.</summary>
        public async Task<Maybe<TValue>> WithDefault(Func<TValue> value) => (await maybeTask).WithDefault(value);

        /// <summary>Gives a default value to a <c>None</c>; a <c>Some</c> does not change.</summary>
        public async Task<Maybe<TValue>> WithDefault(Func<Task<TValue>> value)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? maybe : new(await value());
        }

        /// <summary>
        /// Converts to a <see cref="Result{TValue}"/>: a <c>None</c> becomes a failure with the error, by
        /// default a <see cref="MaybeNoneError"/>.
        /// </summary>
        public async Task<Result<TValue>> MapToResult() => (await maybeTask).MapToResult();

        /// <summary>
        /// Converts to a <see cref="Result{TValue}"/>: a <c>None</c> becomes a failure with the error, by
        /// default a <see cref="MaybeNoneError"/>.
        /// </summary>
        public async Task<Result<TValue>> MapToResult(Func<Error> error) => (await maybeTask).MapToResult(error);

        /// <summary>
        /// Converts to a <see cref="Result{TValue}"/>: a <c>None</c> becomes a failure with the error, by
        /// default a <see cref="MaybeNoneError"/>.
        /// </summary>
        public async Task<Result<TValue>> MapToResult(Func<Task<Error>> error)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? new(maybe.SomeValue) : new(await error());
        }
    }
}
