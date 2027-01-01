using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>The operations of a <see cref="Maybe{T}"/> on a task of it.</summary>
public static partial class MaybeAsyncExtensions
{
    extension<TValue>(Task<Maybe<TValue>> maybeTask)
    {
        /// <summary>Replaces the value with a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(TNewValue? value)
            => (await maybeTask).Map(value);

        /// <summary>Replaces the value with a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(TNewValue? value) where TNewValue : struct
            => (await maybeTask).Map(value);

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TNewValue?> map)
            => (await maybeTask).Map(map);

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<Task<TNewValue?>> map)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? Maybe.From(await map()) : default;
        }

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<ValueTask<TNewValue?>> map)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? Maybe.From(await map()) : default;
        }

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TNewValue?> map) where TNewValue : struct
            => (await maybeTask).Map(map);

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<Task<TNewValue?>> map) where TNewValue : struct
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? Maybe.From(await map()) : default;
        }

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<ValueTask<TNewValue?>> map) where TNewValue : struct
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? Maybe.From(await map()) : default;
        }

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        public async Task<Maybe<Unit>> Map(Action action)
            => (await maybeTask).Map(action);

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<Unit>> Map(Func<Task> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsNone) return default;
            await action();
            return Unit.Instance;
        }

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        public async Task<Maybe<Unit>> Map(Func<ValueTask> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsNone) return default;
            await action();
            return Unit.Instance;
        }

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, TNewValue?> map)
            => (await maybeTask).Map(map);

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue?>> map)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? Maybe.From(await map(maybe.SomeValue)) : default;
        }

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue?>> map)
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? Maybe.From(await map(maybe.SomeValue)) : default;
        }

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, TNewValue?> map) where TNewValue : struct
            => (await maybeTask).Map(map);

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue?>> map) where TNewValue : struct
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? Maybe.From(await map(maybe.SomeValue)) : default;
        }

        /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
        public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue?>> map) where TNewValue : struct
        {
            var maybe = await maybeTask;
            return maybe.IsSome ? Maybe.From(await map(maybe.SomeValue)) : default;
        }

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        public async Task<Maybe<Unit>> Map(Action<TValue> action)
            => (await maybeTask).Map(action);

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        [OverloadResolutionPriority(1)]
        public async Task<Maybe<Unit>> Map(Func<TValue, Task> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsNone) return default;
            await action(maybe.SomeValue);
            return Unit.Instance;
        }

        /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
        public async Task<Maybe<Unit>> Map(Func<TValue, ValueTask> action)
        {
            var maybe = await maybeTask;
            if (maybe.IsNone) return default;
            await action(maybe.SomeValue);
            return Unit.Instance;
        }
    }
}
