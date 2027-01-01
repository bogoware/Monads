namespace Bogoware.Monads;

/// <summary>
/// What a <see cref="Maybe{TValue}"/> says without its type of value.
/// </summary>
public interface IMaybe
{
    bool IsSome { get; }
    bool IsNone { get; }
}

