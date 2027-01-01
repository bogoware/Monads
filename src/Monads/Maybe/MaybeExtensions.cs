using System.Runtime.CompilerServices;

// ReSharper disable UnusedMember.Global

// ReSharper disable PossibleMultipleEnumeration

namespace Bogoware.Monads;

public static class MaybeExtensions
{
    /// <summary>
    /// Bind the maybe and, possibly, to a new one.
    /// </summary>
    public static Maybe<TNewValue> Bind<TValue, TNewValue>(this Maybe<TValue> maybe, Func<Maybe<TNewValue>> map)
        => maybe.IsSome ? map() : Maybe<TNewValue>.None;

    /// <inheritdoc cref="Bind{TValue,TResult}(Bogoware.Monads.Maybe{TValue},System.Func{Bogoware.Monads.Maybe{TResult}})"/>
    public static Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(
        this Maybe<TValue> maybe,
        Func<Task<Maybe<TNewValue>>> map
    )
        => maybe.IsSome ? map() : Task.FromResult(Maybe<TNewValue>.None);

    /// <summary>
    /// Maps a new value for both state of a <see cref="Maybe{T}"/> 
    /// </summary>
    public static TResult Match<TValue, TResult>(this Maybe<TValue> maybe, TResult resultOnValue, TResult resultOnNone)
        => maybe.IsSome ? resultOnValue : resultOnNone;

    /// <inheritdoc cref="Match{TValue,TResult}(Bogoware.Monads.Maybe{TValue},TResult,TResult)"/>
    public static TResult Match<TValue, TResult>(
        this Maybe<TValue> maybe,
        Func<TResult> resultOnValue,
        TResult resultOnNone
    )
        => maybe.IsSome ? resultOnValue() : resultOnNone;

    /// <inheritdoc cref="Match{TValue,TResult}(Bogoware.Monads.Maybe{TValue},TResult,TResult)"/>
    public static TResult Match<TValue, TResult>(
        this Maybe<TValue> maybe,
        TResult resultOnValue,
        Func<TResult> resultOnNone
    )
        => maybe.IsSome ? resultOnValue : resultOnNone();

    /// <inheritdoc cref="Match{TValue,TResult}(Bogoware.Monads.Maybe{TValue},TResult,TResult)"/>
    public static TResult Match<TValue, TResult>(
        this Maybe<TValue> maybe,
        Func<TResult> resultOnValue,
        Func<TResult> resultOnNone
    )
        => maybe.IsSome ? resultOnValue() : resultOnNone();

    /// <inheritdoc cref="Match{TValue,TResult}(Bogoware.Monads.Maybe{TValue},TResult,TResult)"/>
    public static Task<TResult> Match<TValue, TResult>(
        this Maybe<TValue> maybe,
        Func<Task<TResult>> resultOnValue,
        TResult resultOnNone
    )
        => maybe.IsSome ? resultOnValue() : Task.FromResult(resultOnNone);

    /// <inheritdoc cref="Match{TValue,TResult}(Bogoware.Monads.Maybe{TValue},TResult,TResult)"/>
    public static Task<TResult> Match<TValue, TResult>(
        this Maybe<TValue> maybe,
        TResult resultOnValue,
        Func<Task<TResult>> resultOnNone
    )
        => maybe.IsSome ? Task.FromResult(resultOnValue) : resultOnNone();

    /// <inheritdoc cref="Match{TValue,TResult}(Bogoware.Monads.Maybe{TValue},TResult,TResult)"/>
    public static Task<TResult> Match<TValue, TResult>(
        this Maybe<TValue> maybe,
        Func<Task<TResult>> resultOnValue,
        Func<Task<TResult>> resultOnNone
    )
        => maybe.IsSome ? resultOnValue() : resultOnNone();

    /// <summary>
    /// Evaluate the <c>predicate</c> applied to the value if present.
    /// Return <c>false</c> in case of <c>None</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Satisfy<TValue>(this Maybe<TValue> maybe, Func<TValue, bool> predicate)
        => maybe.Match(predicate, false);

    /// <inheritdoc cref="Satisfy{TValue}(Bogoware.Monads.Maybe{TValue},System.Func{TValue,System.Threading.Tasks.Task{bool}})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<bool> Satisfy<TValue>(this Maybe<TValue> maybe, Func<TValue, Task<bool>> predicate)
        => await maybe.Match(predicate, false);

    /// <summary>
    /// Execute the action.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly Maybe<TValue> Execute<TValue>(in this Maybe<TValue> maybe, Action<Maybe<TValue>> action)
    {
        action(maybe);
        return ref maybe;
    }

    /// <inheritdoc cref="T:Bogoware.Monads.Maybe`1"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TValue>> Execute<TValue>(this Maybe<TValue> maybe, Func<Maybe<TValue>, Task> action)
    {
        await action(maybe);
        return maybe;
    }

    /// <summary>
    /// Execute the action if the <see cref="Maybe{T}"/> is <c>Some</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly Maybe<TValue> OnSome<TValue>(in this Maybe<TValue> maybe, Action action)
    {
        if (maybe.IsSome) action();
        return ref maybe;
    }

    /// <inheritdoc cref="M:Bogoware.Monads.MaybeExtensions.OnSome``1(Bogoware.Monads.Maybe{``0}@,System.Action)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> OnSome<TNewValue>(this Maybe<TNewValue> maybe, Func<Task> action)
    {
        if (maybe.IsSome) await action();
        return maybe;
    }

    /// <summary>
    /// Execute the action if the <see cref="Maybe{T}"/> is <c>None</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly Maybe<TNewValue> OnNone<TNewValue>(in this Maybe<TNewValue> maybe, Action action)
    {
        if (maybe.IsNone) action();
        return ref maybe;
    }

    /// <inheritdoc cref="M:Bogoware.Monads.MaybeExtensions.OnNone``1(Bogoware.Monads.Maybe{``0}@,System.Action)"/> 
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> OnNone<TNewValue>(this Maybe<TNewValue> maybe, Func<Task> action)
    {
        if (maybe.IsNone) await action();
        return maybe;
    }

    /// <summary>
    /// Map a default value if the current <see cref="Maybe{T}"/> is <c>None</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<TNewValue> WithDefault<TNewValue>(this Maybe<TNewValue> maybe, TNewValue value)
        => maybe.IsSome ? maybe : new(value);

    /// <inheritdoc cref="WithDefault{T}(Bogoware.Monads.Maybe{T},T)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<TNewValue> WithDefault<TNewValue>(this Maybe<TNewValue> maybe, Func<TNewValue> value)
        => maybe.IsSome ? maybe : new(value());

    /// <inheritdoc cref="WithDefault{T}(Bogoware.Monads.Maybe{T},T)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<Maybe<TNewValue>> WithDefault<TNewValue>(
        this Maybe<TNewValue> maybe,
        Func<Task<TNewValue>> value
    )
        => maybe.IsSome ? maybe : new(await value());

    /// <summary>
    /// Convert a <see cref="Maybe{T}"/> to a <see cref="Result{TValue}"/> with a default error in case of <c>None</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> MapToResult<TValue>(this Maybe<TValue> maybe)
        => maybe.Match(
            Result.Success,
            () => Result.Failure<TValue>(MaybeNoneError.Default)
        );

    /// <summary>
    /// Convert a <see cref="Maybe{T}"/> to a <see cref="Result{TValue}"/> with a default error in case of <c>None</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<TValue> MapToResult<TValue>(this Maybe<TValue> maybe, Func<Error> errorFunc)
        => maybe.Match(
            Result.Success,
            () => Result.Failure<TValue>(errorFunc())
        );

    /// <inheritdoc cref="M:Bogoware.Monads.MaybeExtensions.MapToResult``1(Bogoware.Monads.Maybe{``0},System.Func{Bogoware.Monads.Error})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<Result<TValue>> MapToResult<TValue>(this Maybe<TValue> maybe, Func<Task<Error>> errorFunc)
        => maybe.Match(
            Result.Success,
            async () => Result.Failure<TValue>(await errorFunc())
        );
}
