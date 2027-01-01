namespace Bogoware.Monads;

/// <summary>
/// Runtime errors are errors that depends on external factors
/// and are to be considered as exceptional.
/// For example: network errors, file system errors, etc.
/// </summary>
public sealed class RuntimeError : Error
{
    /// <summary>The exception that was thrown.</summary>
    public Exception Exception { get; }
    /// <summary>Creates an error that holds the exception.</summary>
    public RuntimeError(Exception exception)
    {
        Exception = exception ?? throw new ArgumentNullException(nameof(exception));
    }

    /// <summary>The message of the exception.</summary>
    public override string Message => Exception.Message;
}