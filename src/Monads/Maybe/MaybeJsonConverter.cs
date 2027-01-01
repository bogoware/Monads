using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Bogoware.Monads;

/// <summary>
/// Reads and writes a <see cref="Maybe{T}"/> as its value, or as <c>null</c> if there is none. The attribute on
/// <see cref="Maybe{T}"/> applies it: code does not have to register it.
/// </summary>
public sealed class MaybeJsonConverter : JsonConverterFactory
{
    /// <inheritdoc/>
    public override bool CanConvert(Type typeToConvert)
        => typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Maybe<>);

    /// <inheritdoc/>
    [UnconditionalSuppressMessage("Trimming", "IL2067", Justification = "A struct always has its default value")]
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        => ((IJsonConverterSource)RuntimeHelpers.GetUninitializedObject(typeToConvert)).CreateConverter();

    /// <summary>Lets the converter be created without reflection on its type argument.</summary>
    internal interface IJsonConverterSource
    {
        JsonConverter CreateConverter();
    }

    internal sealed class Converter<TValue> : JsonConverter<Maybe<TValue>>
    {
        public override bool HandleNull => true;

        public override Maybe<TValue> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => reader.TokenType == JsonTokenType.Null ? default : new(JsonSerializer.Deserialize(ref reader, TypeInfo(options)));

        public override void Write(Utf8JsonWriter writer, Maybe<TValue> value, JsonSerializerOptions options)
        {
            if (value.IsSome) JsonSerializer.Serialize(writer, value.SomeValue, TypeInfo(options));
            else writer.WriteNullValue();
        }

        private static JsonTypeInfo<TValue> TypeInfo(JsonSerializerOptions options)
            => (JsonTypeInfo<TValue>)options.GetTypeInfo(typeof(TValue));
    }
}
