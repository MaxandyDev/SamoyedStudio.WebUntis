using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebUntis.Common.Infrastructure.Rest.Converters
{
    /// <summary>Reads true and false. Also accepts the texts "true" and "false", which OneRoster 1.1 permits.</summary>
    internal sealed class BooleanConverter : JsonConverter<bool?>
    {
        public override bool? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType is JsonTokenType.True or JsonTokenType.False)
                return reader.GetBoolean();

            string? text = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
            if (text?.Length == 0)
                return null;

            return bool.TryParse(text, out bool value) ? value : throw new JsonException("true or false expected.");
        }

        public override void Write(Utf8JsonWriter writer, bool? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteBooleanValue(value.Value);
            else writer.WriteNullValue();
        }
    }
}
