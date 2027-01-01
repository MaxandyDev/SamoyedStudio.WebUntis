using System.Text.Json.Serialization;
using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Infrastructure.Protocol.Dtos
{
    /// <summary>Event for exactly one group. Unlike the other APIs, this one uses names with underscores.</summary>
    internal sealed class CalendarEventDto
    {
        [JsonPropertyName("event_id")] public required string EventId { get; init; }
        [JsonPropertyName("dates")] public required CalendarDatesDto Dates { get; init; }
        [JsonPropertyName("element_type")] public string? ElementType { get; init; }
        [JsonPropertyName("element_ids")] public IReadOnlyList<long>? ElementIds { get; init; }
        [JsonPropertyName("user_role")] public string? UserRole { get; init; }
        [JsonPropertyName("user_ids")] public IReadOnlyList<long>? UserIds { get; init; }
        [JsonPropertyName("status")] public ECalendarEventStatus? Status { get; init; }
        [JsonPropertyName("summary")] public required string Summary { get; init; }
        [JsonPropertyName("description")] public string? Description { get; init; }
        [JsonPropertyName("calendar_group")] public string? CalendarGroup { get; init; }
        [JsonPropertyName("color")] public string? Color { get; init; }
        [JsonPropertyName("link")] public string? Link { get; init; }
        [JsonPropertyName("location")] public string? Location { get; init; }
        [JsonPropertyName("location_id")] public long? LocationId { get; init; }
    }
}
