namespace Bogoware.Monads;

/// <summary>
/// What a <see cref="Maybe{TValue}"/> says without its type of value.
/// </summary>
public interface IMaybe
{
    /// <summary>Tells if there is a value.</summary>
    bool IsSome { get; }
    /// <summary>Tells if there is no value.</summary>
    bool IsNone { get; }
}

