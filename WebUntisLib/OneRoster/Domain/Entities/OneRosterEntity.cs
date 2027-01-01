using WebUntis.OneRoster.Domain.Enums;

namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>Properties that all OneRoster entries have in common.</summary>
    public abstract class OneRosterEntity
    {
        /// <summary>Id of the entry. Use it for all OneRoster calls.</summary>
        public string SourcedId { get; init; } = "";

        /// <summary>State of the entry.</summary>
        public ERecordStatus Status { get; init; }

        /// <summary>Time of the last change, or null.</summary>
        public DateTimeOffset? LastModified { get; init; }

        /// <summary>
        /// Additional data from WebUntis, unchanged and with the names that the server uses. Upper and lower case of
        /// the names is ignored. Lists and objects are returned as JSON text.
        /// </summary>
        public IReadOnlyDictionary<string, string?> Metadata { get; init; } = new Dictionary<string, string?>();

        private protected OneRosterEntity()
        {
        }
    }
}
