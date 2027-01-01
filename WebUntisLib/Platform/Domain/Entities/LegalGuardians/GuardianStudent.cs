namespace WebUntis.Platform.Domain.Entities.LegalGuardians
{
    /// <summary>Student that a legal guardian is responsible for.</summary>
    public sealed class GuardianStudent
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name.</summary>
        public string? ShortName { get; init; }

        /// <summary>National id. Unique.</summary>
        public string? NationalId { get; init; }

        /// <summary>Last name.</summary>
        public string? LongName { get; init; }
    }
}
