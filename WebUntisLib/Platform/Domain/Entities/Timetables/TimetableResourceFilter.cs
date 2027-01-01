using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Restriction to one element.</summary>
    public sealed class TimetableResourceFilter
    {
        /// <summary>Kind of the element.</summary>
        public EFilterResourceType ResourceType { get; init; }

        /// <summary>Internal WebUntis id, or null.</summary>
        public long? Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternKey { get; init; }
    }
}
