using WebUntis.OneRoster.Domain.Enums;

namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>School year. The id is also the school year id of the Platform API.</summary>
    public sealed class AcademicSession : OneRosterEntity
    {
        /// <summary>Title, e.g. "2025/2026".</summary>
        public string? Title { get; init; }

        /// <summary>First day.</summary>
        public DateOnly? StartDate { get; init; }

        /// <summary>Last day.</summary>
        public DateOnly? EndDate { get; init; }

        /// <summary>Kind of the period.</summary>
        public EAcademicSessionType Type { get; init; }

        /// <summary>School year as sent by the server, e.g. "2026", or null.</summary>
        public string? SchoolYear { get; init; }

        /// <summary>Superordinate period, or null.</summary>
        public EntityReference? Parent { get; init; }

        /// <summary>Subordinate periods.</summary>
        public IReadOnlyList<EntityReference> Children { get; init; } = Array.Empty<EntityReference>();
    }
}
