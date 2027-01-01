using Newtonsoft.Json;
using WebUntis.JsonRpc.Domain.Enums;

namespace WebUntis.JsonRpc.Application.Commands
{
    /// <summary>Command for the element-scoped getClassregEvents endpoint (specific student or klasse).</summary>
    internal sealed class GetClassregEventsForElementCommand
    {
        [JsonProperty("options")]
        public ClassregEventsOptions Options { get; }

        public GetClassregEventsForElementCommand(int startDate, int endDate,
            object elementId, EElementType elementType, EKeyType keyType = EKeyType.Id)
        {
            Options = new ClassregEventsOptions(startDate, endDate, elementId, elementType, keyType);
        }

        public sealed class ClassregEventsOptions
        {
            [JsonProperty("startDate")]
            public int StartDate { get; }

            [JsonProperty("endDate")]
            public int EndDate { get; }

            [JsonProperty("element")]
            public ClassregEventsElement Element { get; }

            public ClassregEventsOptions(int startDate, int endDate,
                object elementId, EElementType elementType, EKeyType keyType)
            {
                StartDate = startDate;
                EndDate = endDate;
                Element = new ClassregEventsElement(elementId, elementType, keyType);
            }
        }

        public sealed class ClassregEventsElement
        {
            [JsonProperty("id")]
            public object Id { get; }

            [JsonProperty("type")]
            public int Type { get; }

            [JsonProperty("keyType")]
            public string KeyType { get; }

            public ClassregEventsElement(object id, EElementType type, EKeyType keyType)
            {
                Id = id;
                Type = (int)type;
                KeyType = keyType switch
                {
                    EKeyType.Name => "name",
                    EKeyType.ExternalKey => "externalkey",
                    _ => "id"
                };
            }
        }
    }
}
