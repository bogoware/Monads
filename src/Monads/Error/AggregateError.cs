using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace Bogoware.Monads;

/// <summary>
/// An error that aggregates multiple errors.
/// </summary>
/// <example>
/// <code>
/// AggregateError errors = [with("Invalid order"), missingName, missingAddress];
/// </code>
/// </example>
[CollectionBuilder(typeof(AggregateError), nameof(Create))]
public sealed class AggregateError : Error
{
    private const string DEFAULT_MESSAGE = "Multiple errors occurred";

    /// <summary>
    /// The errors that were aggregated.
    /// </summary>
    public ReadOnlyCollection<Error> Errors { get; }

    /// <summary>The error message.</summary>
    public override string Message { get; }

    /// <summary>Aggregates the errors under a message.</summary>
    public AggregateError(string message, params IEnumerable<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(errors);
        Message = message;
        Errors = new([.. errors]);
    }

    /// <summary>Aggregates the errors under a default message.</summary>
    public AggregateError(params IEnumerable<Error> errors) : this(DEFAULT_MESSAGE, errors)
    {
    }

    /// <summary>Aggregates the errors under a default message. A collection expression calls it.</summary>
    public static AggregateError Create(ReadOnlySpan<Error> errors) => Create(DEFAULT_MESSAGE, errors);

    /// <summary>Aggregates the errors under a message. A collection expression that starts with <c>with(message)</c> calls it.</summary>
    public static AggregateError Create(string message, ReadOnlySpan<Error> errors) => new(message, errors.ToArray());

    // A collection expression needs a type that foreach accepts. It does not implement IEnumerable<Error>: an
    // AggregateError given to another one would be taken for the list of its errors.
    /// <summary>Enumerates the errors.</summary>
    public IEnumerator<Error> GetEnumerator() => Errors.GetEnumerator();
}
