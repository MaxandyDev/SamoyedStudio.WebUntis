using WebUntis.OneRoster.Domain.Enums;

namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>School. In WebUntis, organizations and schools are the same.</summary>
    public sealed class Organization : OneRosterEntity
    {
        /// <summary>Name of the school.</summary>
        public string? Name { get; init; }

        /// <summary>Kind of the organization.</summary>
        public EOrganizationType Type { get; init; }

        /// <summary>Official identifier of the school, or null.</summary>
        public string? Identifier { get; init; }

        /// <summary>Superordinate organization, or null.</summary>
        public EntityReference? Parent { get; init; }

        /// <summary>Subordinate organizations.</summary>
        public IReadOnlyList<EntityReference> Children { get; init; } = Array.Empty<EntityReference>();
    }
}
