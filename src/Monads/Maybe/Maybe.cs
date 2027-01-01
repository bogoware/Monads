using System.Collections;
using System.Runtime.CompilerServices;

// ReSharper disable UnusedMember.Global

// ReSharper disable ArrangeObjectCreationWhenTypeNotEvident

namespace Bogoware.Monads;

public static class Maybe
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<T> From<T>(T? value) => new(value);

    /// <summary>
    /// Lifts a nullable value type: <c>null</c> becomes <c>None</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<T> From<T>(T? value) where T : struct => value.HasValue ? new(value.Value) : Maybe<T>.None;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<T> From<T>(Maybe<T> maybe) => new(maybe);

    /// <summary>
    /// Creates a <c>Some</c> from a value that is not <c>null</c>.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <c>null</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<T> Some<T>(T value)
    {
        if (value is null) throw new ArgumentNullException(nameof(value));
        return new(value);
    }

    /// <inheritdoc cref="Some{T}(T)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<T> Some<T>(T? value) where T : struct
        => new(value ?? throw new ArgumentNullException(nameof(value)));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<T> Some<T>(Maybe<T> maybe)
    {
        if (maybe.IsNone) throw new MaybeNoneException();

        return new(maybe);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<T> None<T>() => Maybe<T>.None;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Maybe<Unit> None() => Maybe<Unit>.None;
}


/// <summary>
/// Represents an optional value.
/// </summary>
public readonly struct Maybe<TValue> : IMaybe<TValue>, IEquatable<Maybe<TValue>>, IEnumerable<TValue>
{
    private readonly TValue? _value;

    /// <summary>
    /// Is <c>true</c> if the maybe is some, otherwise <c>false</c>.
    /// </summary>
    public bool IsSome { get; }
    /// <summary>
    /// Is <c>true</c> if the maybe is none, otherwise <c>false</c>.
    /// </summary>
    public bool IsNone => !IsSome;
    /// <summary>
    /// Returns the singleton instance of <see cref="Maybe{T}"/> representing the none state.
    /// </summary>
    public static readonly Maybe<TValue> None = default;

    /// <summary>
    /// Gets the value if the maybe is some, otherwise throws a <see cref="MaybeNoneException"/>.
    /// This property is unsafe: prefer <c>Match</c>, <c>Map</c>, <c>IfSome</c> or <c>GetValue</c>, which say what
    /// happens on a <c>None</c>.
    /// </summary>
    /// <exception cref="MaybeNoneException">The maybe is none.</exception>
    public TValue Value => IsSome ? _value! : throw new MaybeNoneException();

    /// <summary>
    /// Initializes a new instance of the <see cref="Maybe{T}"/>.
    /// </summary>
    public Maybe(TValue? value) => (_value, IsSome) = (value, value is not null);

    /// <summary>
    /// Initializes a new instance of the <see cref="Maybe{T}"/>.
    /// </summary>
    public Maybe(Maybe<TValue> maybe) => (_value, IsSome) = (maybe._value, maybe.IsSome);

    /// <summary>
    /// Returns the value if the maybe is some, otherwise throws an exception.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="MaybeNoneException"></exception>
    public TValue GetValueOrThrow() => Value;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    public Maybe<TNewValue> Map<TNewValue>(Func<TValue, TNewValue?> map)
        => IsSome ? Maybe.From(map(_value!)) : Maybe<TNewValue>.None;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue?>> map)
        => IsSome ? Maybe.From(await map(_value!)) : Maybe<TNewValue>.None;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    public Maybe<TNewValue> Map<TNewValue>(Func<TValue, TNewValue?> map) where TNewValue : struct
        => IsSome ? Maybe.From(map(_value!)) : Maybe<TNewValue>.None;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue?>> map) where TNewValue : struct
        => IsSome ? Maybe.From(await map(_value!)) : Maybe<TNewValue>.None;

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    public Maybe<Unit> Map(Action<TValue> action)
    {
        if (IsNone) return Maybe<Unit>.None;
        action(_value!);
        return Maybe.Some(Unit.Instance);
    }

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    public async Task<Maybe<Unit>> Map(Func<TValue, Task> action)
    {
        if (IsNone) return Maybe<Unit>.None;
        await action(_value!);
        return Maybe.Some(Unit.Instance);
    }

    /// <summary>
    /// Bind the maybe and, possibly, to a new one.
    /// </summary> 
    public Maybe<TNewValue> Bind<TNewValue>(Func<TValue, Maybe<TNewValue>> map)
        => IsSome ? map(_value!) : Maybe<TNewValue>.None;

    /// <inheritdoc cref="M:Bogoware.Monads.Maybe`1.Bind``1(System.Func{`0,Bogoware.Monads.Maybe{``0}})"/>
    public Task<Maybe<TNewValue>> Bind<TNewValue>(Func<TValue, Task<Maybe<TNewValue>>> map)
        => IsSome ? map(_value!) : Task.FromResult(Maybe<TNewValue>.None);

    /// <summary>
    /// Maps a new value for both state of a <see cref="Maybe{T}"/> 
    /// </summary>
    public TResult Match<TResult>(Func<TValue, TResult> mapValue, TResult none)
        => IsSome ? mapValue(_value!) : none;

    /// <inheritdoc cref="M:Bogoware.Monads.Maybe`1.Match``1(System.Func{`0,``0},``0)"/>
    public TResult Match<TResult>(Func<TValue, TResult> mapValue, Func<TResult> none)
        => IsSome ? mapValue(_value!) : none();

    /// <inheritdoc cref="M:Bogoware.Monads.Maybe`1.Match``1(System.Func{`0,``0},``0)"/>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> mapValue, TResult none)
        => IsSome ? mapValue(_value!) : Task.FromResult(none);

    /// <inheritdoc cref="M:Bogoware.Monads.Maybe`1.Match``1(System.Func{`0,``0},``0)"/>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> mapValue, Func<TResult> none)
        => IsSome ? mapValue(_value!) : Task.FromResult(none());

    /// <inheritdoc cref="M:Bogoware.Monads.Maybe`1.Match``1(System.Func{`0,``0},``0)"/>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> mapValue, Func<Task<TResult>> none)
        => IsSome ? mapValue(_value!) : none();

    /// <inheritdoc cref="M:Bogoware.Monads.Maybe`1.Match``1(System.Func{`0,``0},``0)"/>
    public Task<TResult> Match<TResult>(Func<TValue, TResult> mapValue, Func<Task<TResult>> none)
        => IsSome ? Task.FromResult(mapValue(_value!)) : none();

    /// <summary>
    /// Execute the action if the <see cref="Maybe{T}"/> is <c>Some</c>.
    /// </summary>
    public Maybe<TValue> IfSome(Action<TValue> action)
    {
        if (IsSome) action(_value!);
        return this;
    }

    /// <inheritdoc cref="M:Bogoware.Monads.Maybe`1.IfSome(System.Action{`0})"/>
    public async Task<Maybe<TValue>> IfSome(Func<TValue, Task> action)
    {
        if (IsSome) await action(_value!);
        return this;
    }

    /// <summary>
    /// Retrieve the value if present or return the <c>defaultValue</c> if missing.
    /// </summary>
    public TValue GetValue(TValue defaultValue)
    {
        if (defaultValue is null) throw new ArgumentNullException(nameof(defaultValue));

        return IsSome ? _value! : defaultValue;
    }

    /// <inheritdoc cref="GetValue(TValue)"/>
    public TValue GetValue(Func<TValue> defaultValue)
    {
        Guard.ThrowIfNull(defaultValue);

        return IsSome ? _value! : defaultValue();
    }

    /// <inheritdoc cref="GetValue(TValue)"/>
    public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
    {
        Guard.ThrowIfNull(defaultValue);
        return IsSome ? _value! : await defaultValue();
    }

    /// <summary>
    /// Returns the value as a <typeparamref name="TNewValue"/> if it is one, be it a derived type, a base type
    /// or an interface of the value, otherwise <c>None</c>.
    /// </summary>
    public Maybe<TNewValue> OfType<TNewValue>()
        => _value is TNewValue value ? new(value) : Maybe<TNewValue>.None;

    IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
    {
        if (IsSome) yield return _value!;
    }

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<TValue>)this).GetEnumerator();

    public override bool Equals(object? obj)
    {
        if (obj is Maybe<TValue> other) return Equals(other);
        return false;
    }

    public bool Equals(Maybe<TValue> other)
    {
        if (IsSome) return other.IsSome && _value!.Equals(other._value);
        return other.IsNone;
    }

    public override int GetHashCode() => _value?.GetHashCode() ?? 0;

    public static bool operator ==(Maybe<TValue> left, Maybe<TValue> right) => left.Equals(right);

    public static bool operator !=(Maybe<TValue> left, Maybe<TValue> right) => !left.Equals(right);

    public override string ToString() =>
        IsNone ? $"None<{typeof(TValue).GetFriendlyTypeName()}>()" : $"Some({_value})";

    public static implicit operator Maybe<TValue>(TValue? value) => new(value);
}
