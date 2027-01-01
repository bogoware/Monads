using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

public readonly partial struct Maybe<TValue>
{
    private static readonly object _none = Monads.None.Instance;

    /// <summary>
    /// What the compiler uses to match a <see cref="Maybe{T}"/> in a <c>switch</c>. Code does not call it.
    /// </summary>
    public interface IUnionMembers
    {
        /// <summary>Creates a <c>Some</c>.</summary>
        static Maybe<TValue> Create(TValue value) => new(value);

        /// <summary>Creates a <c>None</c>.</summary>
        static Maybe<TValue> Create(None none) => default;

        /// <summary>The value or <see cref="Monads.None"/>.</summary>
        object? Value { get; }

        /// <summary>Always <c>true</c>: a missing value is a case of its own.</summary>
        bool HasValue { get; }

        /// <summary>Gets the value of a <c>Some</c>.</summary>
        bool TryGetValue([NotNullWhen(true)] out TValue? value);

        /// <summary>Tells if it is a <c>None</c>.</summary>
        bool TryGetValue(out None none);
    }

    object? IUnionMembers.Value => IsSome ? _value : _none;

    bool IUnionMembers.HasValue => true;

    bool IUnionMembers.TryGetValue([NotNullWhen(true)] out TValue? value)
    {
        value = _value;
        return IsSome;
    }

    bool IUnionMembers.TryGetValue(out None none)
    {
        none = default;
        return IsNone;
    }
}
