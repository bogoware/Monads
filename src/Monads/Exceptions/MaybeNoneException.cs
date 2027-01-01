// ReSharper disable UnusedMember.Global
namespace Bogoware.Monads;

/// <summary>
/// Thrown when attempting to get the value of a <see cref="Maybe{T}"/> that is <c>None</c>.
/// </summary>
public class MaybeNoneException : ArgumentNullException
{
    private const string ERROR_MESSAGE = "The Maybe is None";
    public MaybeNoneException() : base(null, ERROR_MESSAGE)
    {
    }
    public MaybeNoneException(Exception inner)
        : base(ERROR_MESSAGE, inner)
    {
    }
}
