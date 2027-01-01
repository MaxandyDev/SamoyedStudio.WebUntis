using System.Text.Json.Serialization;

namespace WebUntis.Platform.Infrastructure.Protocol.Dtos
{
    internal sealed class CalendarUpdateDto
    {
        [JsonPropertyName("events_add")] public IReadOnlyList<CalendarEventDto>? Add { get; init; }
        [JsonPropertyName("events_update")] public IReadOnlyList<CalendarEventDto>? Update { get; init; }
        [JsonPropertyName("events_delete")] public IReadOnlyList<string>? Delete { get; init; }
    }
}
