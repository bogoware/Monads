using System.Diagnostics.CodeAnalysis;

namespace Bogoware.Monads;

public readonly partial struct Result<TValue>
{
    /// <summary>
    /// What the compiler uses to match a <see cref="Result{TValue}"/> in a <c>switch</c>. Code does not call it.
    /// </summary>
    public interface IUnionMembers
    {
        /// <summary>Creates a success.</summary>
        static Result<TValue> Create(TValue value) => new(value);

        /// <summary>Creates a failure.</summary>
        static Result<TValue> Create(Error error) => new(error);

        /// <summary>The value or the error.</summary>
        object? Value { get; }

        /// <summary>Always <c>true</c>: neither the value nor the error is <c>null</c>.</summary>
        bool HasValue { get; }

        /// <summary>Gets the value of a success.</summary>
        bool TryGetValue([NotNullWhen(true)] out TValue? value);

        /// <summary>Gets the error of a failure.</summary>
        bool TryGetValue([NotNullWhen(true)] out Error? error);
    }

    object? IUnionMembers.Value => IsSuccess ? _value : FailureError;

    bool IUnionMembers.HasValue => true;

    bool IUnionMembers.TryGetValue([NotNullWhen(true)] out TValue? value)
    {
        value = _value;
        return IsSuccess;
    }

    bool IUnionMembers.TryGetValue([NotNullWhen(true)] out Error? error)
    {
        error = IsSuccess ? null : FailureError;
        return IsFailure;
    }
}
