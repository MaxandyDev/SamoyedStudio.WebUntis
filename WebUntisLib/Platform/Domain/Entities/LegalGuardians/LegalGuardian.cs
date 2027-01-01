using WebUntis.Platform.Domain.Entities.Common;

namespace WebUntis.Platform.Domain.Entities.LegalGuardians
{
    /// <summary>Parent or other legal guardian.</summary>
    public sealed class LegalGuardian
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>Last name.</summary>
        public string? LastName { get; init; }

        /// <summary>Unique short name.</summary>
        public string ShortName { get; init; } = "";

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>National id. Unique.</summary>
        public string? NationalId { get; init; }

        /// <summary>First name.</summary>
        public string? Forename { get; init; }

        /// <summary>Degree.</summary>
        public string? Degree { get; init; }

        /// <summary>Grade.</summary>
        public string? Grade { get; init; }

        /// <summary>Postgrade.</summary>
        public string? Postgrade { get; init; }

        /// <summary>Students that the person is responsible for.</summary>
        public IReadOnlyList<GuardianStudent> Students { get; init; } = Array.Empty<GuardianStudent>();

        /// <summary>Address, or null.</summary>
        public PersonAddress? Address { get; init; }

        /// <summary>User account, or null.</summary>
        public PersonAccount? User { get; init; }
    }
}
