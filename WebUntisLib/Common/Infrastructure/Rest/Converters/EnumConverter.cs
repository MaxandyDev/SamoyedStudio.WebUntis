using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebUntis.Common.Domain.Enums;

namespace WebUntis.Common.Infrastructure.Rest.Converters
{
    /// <summary>
    /// Converts between names such as NORMAL_TEACHING_PERIOD and NormalTeachingPeriod. Names that this library does not
    /// know result in the value 0 (Unknown), so that an extension of the API does not break existing programs.
    /// </summary>
    internal sealed class EnumConverter : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert) => typeToConvert.IsEnum;

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
            => (JsonConverter)Activator.CreateInstance(typeof(Converter<>).MakeGenericType(typeToConvert))!;

        private sealed class Converter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
        {
            private static readonly JsonNamingPolicy Names = typeof(TEnum).IsDefined(typeof(LowerCaseNamesAttribute))
                ? JsonNamingPolicy.SnakeCaseLower
                : JsonNamingPolicy.SnakeCaseUpper;

            public override bool HandleNull => true;

            public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.Null)
                    return default;

                string text = reader.TokenType == JsonTokenType.String
                    ? reader.GetString()!.Replace("_", "")
                    : throw new JsonException("Name expected.");

                return text.Length > 0 && char.IsLetter(text[0]) && Enum.TryParse(text, true, out TEnum value) ? value : default;
            }

            public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
            {
                // Sending an unknown value would replace the correct value on the server.
                if (EqualityComparer<TEnum>.Default.Equals(value, default))
                    throw new ArgumentException($"{typeof(TEnum).Name}.{value} cannot be sent to the server.");

                writer.WriteStringValue(Names.ConvertName(value.ToString()));
            }
        }
    }
}
