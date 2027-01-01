using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using WebUntis.Common.Infrastructure.Rest.Converters;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>JSON settings of the OneRoster and Platform APIs.</summary>
    internal static class RestJson
    {
        /// <summary>
        /// Properties are written in camel case. Null is omitted, because the APIs distinguish between
        /// "not sent" (unchanged) and "empty" (delete).
        /// </summary>
        public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { KeepDefaultInsteadOfNull } },
            Converters =
            {
                new TextConverter(), new BooleanConverter(), new DateConverter(), new TimestampConverter(),
                new LocalTimeConverter(), new EnumConverter()
            }
        };

        /// <summary>
        /// If the server sends null, the default value of the property remains, e.g. an empty list. Callers therefore do not
        /// have to distinguish between missing, null and empty lists.
        /// </summary>
        private static void KeepDefaultInsteadOfNull(JsonTypeInfo type)
        {
            foreach (JsonPropertyInfo property in type.Properties)
            {
                if (property.Set is not { } set || property.PropertyType.IsValueType)
                    continue;

                property.Set = (target, value) =>
                {
                    if (value != null)
                        set(target, value);
                };
            }
        }
    }
}
