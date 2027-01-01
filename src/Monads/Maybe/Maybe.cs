using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

// ReSharper disable UnusedMember.Global

// ReSharper disable ArrangeObjectCreationWhenTypeNotEvident

namespace Bogoware.Monads;

/// <summary>Creates a <see cref="Maybe{T}"/>.</summary>
public static class Maybe
{
    /// <summary>Gives the value, or a <c>None</c> if it is <c>null</c>.</summary>
    public static Maybe<T> From<T>(T? value) => new(value);

    /// <summary>
    /// Lifts a nullable value type: <c>null</c> becomes <c>None</c>.
    /// </summary>
    public static Maybe<T> From<T>(T? value) where T : struct => value.HasValue ? new(value.Value) : Maybe<T>.None;

    /// <summary>Gives the same <see cref="Maybe{T}"/>.</summary>
    public static Maybe<T> From<T>(Maybe<T> maybe) => new(maybe);

    /// <summary>
    /// Creates a <c>Some</c>. A <c>null</c> becomes <c>None</c>, as everywhere in the library.
    /// </summary>
    public static Maybe<T> Some<T>(T? value) => new(value);

    /// <summary>Gives the value, or a <c>None</c> if it is <c>null</c>.</summary>
    public static Maybe<T> Some<T>(T? value) where T : struct => From(value);

    /// <summary>Gives the same <see cref="Maybe{T}"/>, which has to have a value: a <c>None</c> throws a <see cref="MaybeNoneException"/>.</summary>
    public static Maybe<T> Some<T>(Maybe<T> maybe)
    {
        if (maybe.IsNone) throw new MaybeNoneException();

        return new(maybe);
    }

    /// <summary>Gives a <c>None</c>.</summary>
    public static Maybe<T> None<T>() => Maybe<T>.None;

    /// <summary>Gives a <c>None</c> of <see cref="Unit"/>.</summary>
    public static Maybe<Unit> None() => Maybe<Unit>.None;
}


/// <summary>
/// A value that may be missing: a union of <typeparamref name="TValue"/> and <see cref="Monads.None"/>.
/// </summary>
/// <example>
/// <code>
/// var title = maybe switch { string found =&gt; found, None =&gt; "missing" };
/// </code>
/// </example>
/// <remarks>A <c>Maybe&lt;None&gt;</c> is not supported: its two cases would be the same type.</remarks>
[Union]
[JsonConverter(typeof(MaybeJsonConverter))]
public readonly partial struct Maybe<TValue> : IMaybe, IEquatable<Maybe<TValue>>, Maybe<TValue>.IUnionMembers,
    MaybeJsonConverter.IJsonConverterSource
{
    private readonly TValue? _value;

    /// <summary>The value, meaningful only on a <c>Some</c>.</summary>
    internal TValue SomeValue => _value!;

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
    /// Initializes a new instance of the <see cref="Maybe{T}"/>.
    /// </summary>
    public Maybe(TValue? value) => (_value, IsSome) = (value, value is not null);

    /// <summary>
    /// Initializes a new instance of the <see cref="Maybe{T}"/>.
    /// </summary>
    public Maybe(Maybe<TValue> maybe) => (_value, IsSome) = (maybe._value, maybe.IsSome);

    /// <summary>
    /// Returns the value if the maybe is some, otherwise throws a <see cref="MaybeNoneException"/>.
    /// This method is unsafe: prefer <c>Match</c>, <c>Map</c>, <c>OnSome</c> or <c>GetValue</c>, which say what
    /// happens on a <c>None</c>.
    /// </summary>
    /// <exception cref="MaybeNoneException">The maybe is none.</exception>
    public TValue GetValueOrThrow() => IsSome ? _value! : throw new MaybeNoneException();

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    public Maybe<TNewValue> Map<TNewValue>(Func<TValue, TNewValue?> map)
        => IsSome ? Maybe.From(map(_value!)) : default;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue?>> map)
        => IsSome ? Maybe.From(await map(_value!)) : default;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue?>> map)
        => IsSome ? Maybe.From(await map(_value!)) : default;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    public Maybe<TNewValue> Map<TNewValue>(Func<TValue, TNewValue?> map) where TNewValue : struct
        => IsSome ? Maybe.From(map(_value!)) : default;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue?>> map) where TNewValue : struct
        => IsSome ? Maybe.From(await map(_value!)) : default;

    /// <summary>Maps the value to a new one; <c>null</c> becomes <c>None</c>.</summary>
    public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue?>> map) where TNewValue : struct
        => IsSome ? Maybe.From(await map(_value!)) : default;

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    public Maybe<Unit> Map(Action<TValue> action)
    {
        if (IsNone) return default;
        action(_value!);
        return Unit.Instance;
    }

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Maybe<Unit>> Map(Func<TValue, Task> action)
    {
        if (IsNone) return default;
        await action(_value!);
        return Unit.Instance;
    }

    /// <summary>Runs the action on <c>Some</c>, and returns <c>Some(Unit)</c>; <c>None</c> stays <c>None</c>.</summary>
    public async Task<Maybe<Unit>> Map(Func<TValue, ValueTask> action)
    {
        if (IsNone) return default;
        await action(_value!);
        return Unit.Instance;
    }

    /// <summary>Goes on with the operation that gives another <see cref="Maybe{T}"/>, if there is a value.</summary>
    public Maybe<TNewValue> Bind<TNewValue>(Func<TValue, Maybe<TNewValue>> map)
        => IsSome ? map(_value!) : default;

    /// <summary>Goes on with the operation that gives another <see cref="Maybe{T}"/>, if there is a value.</summary>
    public Task<Maybe<TNewValue>> Bind<TNewValue>(Func<TValue, Task<Maybe<TNewValue>>> map)
        => IsSome ? map(_value!) : NoneTask<TNewValue>.Instance;

    /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
    public TResult Match<TResult>(Func<TValue, TResult> value, TResult none)
        => IsSome ? value(_value!) : none;

    /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
    public TResult Match<TResult>(Func<TValue, TResult> value, Func<TResult> none)
        => IsSome ? value(_value!) : none();

    /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
    public Task<TResult> Match<TResult>(Func<TValue, TResult> value, Func<Task<TResult>> none)
        => IsSome ? Task.FromResult(value(_value!)) : none();

    /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, TResult none)
        => IsSome ? value(_value!) : Task.FromResult(none);

    /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, Func<TResult> none)
        => IsSome ? value(_value!) : Task.FromResult(none());

    /// <summary>Gives the result of the first function on the value, or the second argument if there is none.</summary>
    public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, Func<Task<TResult>> none)
        => IsSome ? value(_value!) : none();

    /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
    public Maybe<TValue> OnSome(Action<TValue> action)
    {
        if (IsSome) action(_value!);
        return this;
    }

    /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Maybe<TValue>> OnSome(Func<TValue, Task> action)
    {
        if (IsSome) await action(_value!);
        return this;
    }

    /// <summary>Runs the action if there is a value, and returns the same <see cref="Maybe{T}"/>.</summary>
    public async Task<Maybe<TValue>> OnSome(Func<TValue, ValueTask> action)
    {
        if (IsSome) await action(_value!);
        return this;
    }

    /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
    public Maybe<TValue> OnEither(Action<Maybe<TValue>> action)
    {
        action(this);
        return this;
    }

    /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
    [OverloadResolutionPriority(1)]
    public async Task<Maybe<TValue>> OnEither(Func<Maybe<TValue>, Task> action)
    {
        await action(this);
        return this;
    }

    /// <summary>Runs the action in both cases, and returns the same <see cref="Maybe{T}"/>.</summary>
    public async Task<Maybe<TValue>> OnEither(Func<Maybe<TValue>, ValueTask> action)
    {
        await action(this);
        return this;
    }

    /// <summary>Returns the value, or the default one if there is none.</summary>
    public TValue GetValue(TValue defaultValue)
    {
        if (defaultValue is null) throw new ArgumentNullException(nameof(defaultValue));
        return IsSome ? _value! : defaultValue;
    }

    /// <summary>Returns the value, or the default one if there is none.</summary>
    public TValue GetValue(Func<TValue> defaultValue)
    {
        ArgumentNullException.ThrowIfNull(defaultValue);
        return IsSome ? _value! : defaultValue();
    }

    /// <summary>Returns the value, or the default one if there is none.</summary>
    public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
    {
        ArgumentNullException.ThrowIfNull(defaultValue);
        return IsSome ? _value! : await defaultValue();
    }

    /// <summary>Tells if there is a value and it satisfies the predicate.</summary>
    public bool Satisfy(Func<TValue, bool> predicate) => IsSome && predicate(_value!);

    /// <summary>Tells if there is a value and it satisfies the predicate.</summary>
    public Task<bool> Satisfy(Func<TValue, Task<bool>> predicate)
        => IsSome ? predicate(_value!) : Task.FromResult(false);

    /// <summary>
    /// Returns the value as a <typeparamref name="TNewValue"/> if it is one, be it a derived type, a base type
    /// or an interface of the value, otherwise <c>None</c>.
    /// </summary>
    public Maybe<TNewValue> OfType<TNewValue>()
        => _value is TNewValue value ? new(value) : Maybe<TNewValue>.None;

    public override bool Equals(object? obj)
    {
        if (obj is Maybe<TValue> other) return Equals(other);
        return false;
    }

    public bool Equals(Maybe<TValue> other)
    {
        return IsSome == other.IsSome && EqualityComparer<TValue?>.Default.Equals(_value, other._value);
    }

    public override int GetHashCode() => _value?.GetHashCode() ?? 0;

    public static bool operator ==(Maybe<TValue> left, Maybe<TValue> right) => left.Equals(right);

    public static bool operator !=(Maybe<TValue> left, Maybe<TValue> right) => !left.Equals(right);

    public override string ToString() =>
        IsNone ? $"None<{typeof(TValue).GetFriendlyTypeName()}>()" : $"Some({_value})";

    JsonConverter MaybeJsonConverter.IJsonConverterSource.CreateConverter() => new MaybeJsonConverter.Converter<TValue>();

    /// <summary>Turns a value into a <c>Some</c>, and <c>null</c> into a <c>None</c>.</summary>
    public static implicit operator Maybe<TValue>(TValue? value) => new(value);

    /// <summary>Turns <see cref="Monads.None"/> into the <c>None</c> of this type.</summary>
    public static implicit operator Maybe<TValue>(None none) => default;
}
