namespace WebUntis.Platform.Domain.Entities.Common
{
    /// <summary>Short form of a master data entry, e.g. a department or a building.</summary>
    public sealed class MasterDataReference
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name.</summary>
        public string? ShortName { get; init; }

        /// <summary>Long name.</summary>
        public string? LongName { get; init; }
    }
}
