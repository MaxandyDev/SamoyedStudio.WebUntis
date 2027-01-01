using System.Text.Json;
using System.Text.Json.Serialization;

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
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
    }
}
