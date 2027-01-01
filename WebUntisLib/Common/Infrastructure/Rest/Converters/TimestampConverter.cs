using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebUntis.Common.Infrastructure.Rest.Converters
{
    /// <summary>Reads a point in time. A missing time zone means UTC, empty text means no value.</summary>
    internal sealed class TimestampConverter : JsonConverter<DateTimeOffset?>
    {
        public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? text = reader.TokenType == JsonTokenType.String ? reader.GetString() : throw new JsonException("Point in time expected.");
            if (string.IsNullOrEmpty(text))
                return null;

            return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset value)
                ? value
                : throw new JsonException("Point in time in ISO 8601 format expected.");
        }

        public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteStringValue(value.Value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.FFF'Z'", CultureInfo.InvariantCulture));
            else writer.WriteNullValue();
        }
    }
}
