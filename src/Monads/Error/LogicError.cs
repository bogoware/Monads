// ReSharper disable MemberCanBeProtected.Global
// ReSharper disable UnusedMember.Global
namespace Bogoware.Monads;

/// <summary>
/// Represents a logic error, that is an error that is caused by a
/// logical flaw in the application.
/// A logic error is not caused by an external factor,
/// such as a network error or a file system error.
/// Logic errors are usually caused by invalid input or invalid state and should be
/// treated programmatically.
///  
/// This class can be further inherited to model specific domain error needs.
/// Two errors are equal if they have the same type and the same message: a derived class with
/// other data has to override <see cref="Equals(LogicError)"/> to compare that too.
/// </summary>
/// <example>
/// public class DomainError: LogicError
/// {
/// 	public enum ErrorSeverity
/// 	{
/// 		Low,
/// 		Medium,
/// 		High
/// 	}
/// 	
/// 	public int Code { get; }
/// 	public ErrorSeverity Severity { get; }
/// 	public DomainError(string message, int code, ErrorSeverity severity = ErrorSeverity.Low)
/// 		: base(message)
/// 	{
/// 		Code = code;
/// 		Severity = severity;
/// 	}
/// }
/// </example>
public class LogicError : Error, IEquatable<LogicError>
{
    /// <summary>What went wrong, in words.</summary>
    public override string Message { get; }
    /// <summary>Creates an error with its message.</summary>
    public LogicError(string message)
    {
        if (message is null) throw new ArgumentNullException(nameof(message));
        Message = message;
    }

    /// <summary>Tells if the other error has the same type and the same message. Override it if yours has other data.</summary>
    public virtual bool Equals(LogicError? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return GetType() == other.GetType() && Message == other.Message;
    }

    public override bool Equals(object? obj) => Equals(obj as LogicError);

    public override int GetHashCode() => Message.GetHashCode();

    public static bool operator ==(LogicError? left, LogicError? right) => Equals(left, right);

    public static bool operator !=(LogicError? left, LogicError? right) => !Equals(left, right);
    /// <summary>Gives the message.</summary>
    public void Deconstruct(out string message)
    {
        message = Message;
    }

    public override string ToString() => $"""LogicError: "{Message}".""";

    /// <summary>Turns a text into an error with that message.</summary>
    public static implicit operator LogicError(string message) => new(message);
}
