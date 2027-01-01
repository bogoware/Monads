using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>The operations of a <see cref="Maybe{T}"/> whose functions do not take its value.</summary>
public static partial class MaybeExtensions
{
    extension<TValue>(Maybe<TValue> maybe)
    {
        /// <summary>Replaces the value with a new one; <c>null</c> becomes <c>None</c>.</summary>
        public Maybe<TNewValue> Map<TNewValue>(TNewValue? value)
            => maybe.IsSome ? Maybe.From(value) : default;

        /// <summary>Replaces the value with a new one; <c>null</c> becomes <c>None</c>.</summary>
        public Maybe<TNewValue> Map<TNewValue>(TNewValue? value) where TNewValue : struct
            => maybe.IsSome ? Maybe.From(value) : default;

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public Maybe<TNewValue> Map<TNewValue>(Func<TNewValue?> map)
            => maybe.IsSome ? Maybe.From(map()) : default;

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<Task<TNewValue?>> map)
            => maybe.IsSome ? Maybe.From(await map()) : default;

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<ValueTask<TNewValue?>> map)
            => maybe.IsSome ? Maybe.From(await map()) : default;

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public Maybe<TNewValue> Map<TNewValue>(Func<TNewValue?> map) where TNewValue : struct
            => maybe.IsSome ? Maybe.From(map()) : default;

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<Task<TNewValue?>> map) where TNewValue : struct
            => maybe.IsSome ? Maybe.From(await map()) : default;

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<ValueTask<TNewValue?>> map) where TNewValue : struct
            => maybe.IsSome ? Maybe.From(await map()) : default;

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        public Maybe<Unit> Map(Action action)
        {
            if (maybe.IsNone) return default;
            action();
            return Unit.Instance;
        }

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<Unit>> Map(Func<Task> action)
        {
            if (maybe.IsNone) return default;
            await action();
            return Unit.Instance;
        }

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        public async Task<Maybe<Unit>> Map(Func<ValueTask> action)
        {
            if (maybe.IsNone) return default;
            await action();
            return Unit.Instance;
        }

        /// <summary>Goes on with the operation that gives another <see cref="Maybe{T}"/>, if there is a value.</summary>
        public Maybe<TNewValue> Bind<TNewValue>(Func<Maybe<TNewValue>> map)
            => maybe.IsSome ? map() : default;

        /// <summary>Goes on with the operation that gives another <see cref="Maybe{T}"/>, if there is a value.</summary>
        public Task<Maybe<TNewValue>> Bind<TNewValue>(Func<Task<Maybe<TNewValue>>> map)
            => maybe.IsSome ? map() : Task.FromResult(default(Maybe<TNewValue>));

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public Maybe<TValue> OnSome(Action action)
        {
            if (maybe.IsSome) action();
            return maybe;
        }

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TValue>> OnSome(Func<Task> action)
        {
            if (maybe.IsSome) await action();
            return maybe;
        }

        /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnSome(Func<ValueTask> action)
        {
            if (maybe.IsSome) await action();
            return maybe;
        }

        /// <summary>Runs the action if there is no value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public Maybe<TValue> OnNone(Action action)
        {
            if (maybe.IsNone) action();
            return maybe;
        }

        /// <summary>Runs the action if there is no value, and returns the same <see cref="Maybe{T}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TValue>> OnNone(Func<Task> action)
        {
            if (maybe.IsNone) await action();
            return maybe;
        }

        /// <summary>Runs the action if there is no value, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnNone(Func<ValueTask> action)
        {
            if (maybe.IsNone) await action();
            return maybe;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        public Maybe<TValue> OnEither(Action action)
        {
            action();
            return maybe;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TValue>> OnEither(Func<Task> action)
        {
            await action();
            return maybe;
        }

        /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
        public async Task<Maybe<TValue>> OnEither(Func<ValueTask> action)
        {
            await action();
            return maybe;
        }

        /// <summary>Returns the value, or the default one if there is none.</summary>
        public TValue GetValue(TValue defaultValue)
        {
            if (defaultValue is null) throw new ArgumentNullException(nameof(defaultValue));
            return maybe.IsSome ? maybe.SomeValue : defaultValue;
        }

        /// <summary>Returns the value, or the default one if there is none.</summary>
        public TValue GetValue(Func<TValue> defaultValue)
        {
            ArgumentNullException.ThrowIfNull(defaultValue);
            return maybe.IsSome ? maybe.SomeValue : defaultValue();
        }

        /// <summary>Returns the value, or the default one if there is none.</summary>
        public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
        {
            ArgumentNullException.ThrowIfNull(defaultValue);
            return maybe.IsSome ? maybe.SomeValue : await defaultValue();
        }

        /// <summary>Gives a default value to a <c>None</c>; a <c>Some</c> does not change.</summary>
        public Maybe<TValue> WithDefault(TValue value) => maybe.IsSome ? maybe : new(value);

        /// <summary>Gives a default value to a <c>None</c>; a <c>Some</c> does not change.</summary>
        public Maybe<TValue> WithDefault(Func<TValue> value) => maybe.IsSome ? maybe : new(value());

        /// <summary>Gives a default value to a <c>None</c>; a <c>Some</c> does not change.</summary>
        public async Task<Maybe<TValue>> WithDefault(Func<Task<TValue>> value)
            => maybe.IsSome ? maybe : new(await value());

        /// <summary>
        /// Converts to a <see cref="Result{TValue}"/>: a <c>None</c> becomes a failure with the error, by
        /// default a <see cref="MaybeNoneError"/>.
        /// </summary>
        public Result<TValue> MapToResult()
            => maybe.IsSome ? new(maybe.SomeValue) : new(MaybeNoneError.Default);

        /// <summary>
        /// Converts to a <see cref="Result{TValue}"/>: a <c>None</c> becomes a failure with the error, by
        /// default a <see cref="MaybeNoneError"/>.
        /// </summary>
        public Result<TValue> MapToResult(Func<Error> error)
            => maybe.IsSome ? new(maybe.SomeValue) : new(error());

        /// <summary>
        /// Converts to a <see cref="Result{TValue}"/>: a <c>None</c> becomes a failure with the error, by
        /// default a <see cref="MaybeNoneError"/>.
        /// </summary>
        public async Task<Result<TValue>> MapToResult(Func<Task<Error>> error)
            => maybe.IsSome ? new(maybe.SomeValue) : new(await error());
    }
}
