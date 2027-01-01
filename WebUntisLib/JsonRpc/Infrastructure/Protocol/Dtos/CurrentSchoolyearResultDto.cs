using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebUntis.JsonRpc.Domain.Entities;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    /// <summary>
    /// Result of getCurrentSchoolyear. Accepts the documented array with one item as well as a single object.
    /// Schoolyear is null if the array is empty.
    /// </summary>
    [JsonConverter(typeof(CurrentSchoolyearResultConverter))]
    internal sealed class CurrentSchoolyearResultDto
    {
        public SchoolyearDto Schoolyear { get; set; }
    }

    internal sealed class CurrentSchoolyearResultConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType) => objectType == typeof(CurrentSchoolyearResultDto);

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JToken token = JToken.Load(reader);
            if (token is JArray array)
                token = array.Count > 0 ? array[0] : null;

            return new CurrentSchoolyearResultDto
            {
                Schoolyear = token?.ToObject<SchoolyearDto>(serializer)
            };
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
            => throw new NotSupportedException();
    }
}
