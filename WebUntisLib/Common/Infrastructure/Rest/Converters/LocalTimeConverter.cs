using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebUntis.Common.Infrastructure.Rest.Converters
{
    /// <summary>
    /// Reads a time in the time zone of the school. The time is never converted to the time zone of this computer. If the
    /// server marks it as UTC, the kind of the result is <see cref="DateTimeKind.Utc"/>, otherwise it is unspecified.
    /// </summary>
    internal sealed class LocalTimeConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? text = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
            if (!DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset value))
                throw new JsonException("Time in ISO 8601 format expected.");

            return DateTime.SpecifyKind(value.DateTime, text!.EndsWith('Z') ? DateTimeKind.Utc : DateTimeKind.Unspecified);
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture));
    }
}
