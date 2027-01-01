namespace Bogoware.Monads;

/// <summary>Marks a success in the error field of a <see cref="Result{TValue}"/>, so that it needs no flag of its own.</summary>
/// <remarks>In a class of its own: a static field of <see cref="Result"/> that builds a success could run before it.</remarks>
internal static class SuccessMarker
{
    internal static readonly Error Instance = new LogicError("This error marks a success, and no failure has it");
}

/// <summary>The completed task of a <c>None</c>, one for each type.</summary>
internal static class NoneTask<TValue>
{
    internal static readonly Task<Maybe<TValue>> Instance = Task.FromResult(default(Maybe<TValue>));
}
