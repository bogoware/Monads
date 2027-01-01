// ReSharper disable UnusedMemberInSuper.Global

namespace Bogoware.Monads;

/// <summary>Any <see cref="Result{T}"/>, whatever the type of its value.</summary>
public interface IResult
{
    /// <summary>Tells if it is a success.</summary>
    bool IsSuccess { get; }
    /// <summary>Tells if it is a failure.</summary>
    bool IsFailure { get; }
    /// <summary>Returns the error of a failure, otherwise throws a <see cref="ResultSuccessException"/>.</summary>
    public Error GetErrorOrThrow();
}

