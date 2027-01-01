namespace Bogoware.Monads;

/// <summary>The error of a <c>None</c> that became a <see cref="Result{T}"/> without an error of its own.</summary>
public class MaybeNoneError(string message) : LogicError(message)
{
    /// <summary>The error with the default message.</summary>
    public static readonly MaybeNoneError Default = new("The maybe is none.");
}