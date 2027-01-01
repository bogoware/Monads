using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bogoware.Monads;

/// <summary>
/// Refuses to read and write a <see cref="Result{TValue}"/>: an error has no form that can be read back, so the caller
/// chooses what to send in each case.
/// </summary>
public sealed class ResultJsonConverter : JsonConverterFactory
{
    private const string MESSAGE =
        "A Result has no JSON form: use a switch or Match to choose what to write for its value and for its error.";

    /// <inheritdoc/>
    public override bool CanConvert(Type typeToConvert)
        => typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Result<>);

    /// <inheritdoc/>
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        => throw new NotSupportedException(MESSAGE);
}
