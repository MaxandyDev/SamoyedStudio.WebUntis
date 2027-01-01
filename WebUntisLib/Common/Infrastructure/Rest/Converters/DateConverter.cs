using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebUntis.Common.Infrastructure.Rest.Converters
{
    /// <summary>Reads a date such as "2025-09-01". A time after the date is ignored, empty text means no date.</summary>
    internal sealed class DateConverter : JsonConverter<DateOnly?>
    {
        private const string Format = "yyyy-MM-dd";

        public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? text = reader.TokenType == JsonTokenType.String ? reader.GetString() : throw new JsonException("Date expected.");
            if (string.IsNullOrEmpty(text))
                return null;

            string date = text.Length > Format.Length && text[Format.Length] == 'T' ? text[..Format.Length] : text;
            return DateOnly.TryParseExact(date, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly value)
                ? value
                : throw new JsonException("Date in the format yyyy-MM-dd expected.");
        }

        public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteStringValue(value.Value.ToString(Format, CultureInfo.InvariantCulture));
            else writer.WriteNullValue();
        }
    }
}
