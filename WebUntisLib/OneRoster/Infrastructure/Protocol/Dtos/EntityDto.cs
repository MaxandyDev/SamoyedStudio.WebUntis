using System.Text.Json;

namespace WebUntis.OneRoster.Infrastructure.Protocol.Dtos
{
    internal abstract class EntityDto
    {
        public string? SourcedId { get; init; }
        public string? Status { get; init; }
        public DateTimeOffset? DateLastModified { get; init; }
        public JsonElement? Metadata { get; init; }
    }
}
