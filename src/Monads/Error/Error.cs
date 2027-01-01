namespace Bogoware.Monads;

/// <summary>
/// The error of a failed <see cref="Result{TValue}"/>. It is always a <see cref="LogicError"/>, a
/// <see cref="RuntimeError"/> or an <see cref="AggregateError"/>, so a <c>switch</c> that handles the three is complete.
/// The errors of an application extend <see cref="LogicError"/>.
/// </summary>
public closed class Error
{
    /// <summary>
    /// The error message.
    /// </summary>
    public abstract string Message { get; }
}
