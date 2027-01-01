namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>Link to another OneRoster entry.</summary>
    public sealed class EntityReference
    {
        /// <summary>Id of the other entry.</summary>
        public string SourcedId { get; init; } = "";

        /// <summary>Kind of the other entry as sent by the server, e.g. "org" or "academicSession", or null.</summary>
        public string? Type { get; init; }

        /// <summary>Address of the other entry, or null.</summary>
        public string? Href { get; init; }
    }
}
