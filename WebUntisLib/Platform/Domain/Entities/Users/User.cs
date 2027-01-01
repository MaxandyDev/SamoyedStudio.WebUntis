using WebUntis.Platform.Domain.Entities.Common;
using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Users
{
    /// <summary>User account of any role, also without a person in the master data.</summary>
    public sealed class User
    {
        /// <summary>Unique id of the user, which the server assigns.</summary>
        public string ExternUuid { get; init; } = "";

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Login name.</summary>
        public string Name { get; init; } = "";

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>Shows whether the account is enabled.</summary>
        public bool Enabled { get; init; }

        /// <summary>Shows whether the account is locked.</summary>
        public bool AccountLocked { get; init; }

        /// <summary>Role.</summary>
        public EUserRole Role { get; init; }

        /// <summary>Person in the master data, or null.</summary>
        public UserPerson? Person { get; init; }

        /// <summary>User group, which determines the rights.</summary>
        public UserGroup? UserGroup { get; init; }

        /// <summary>Department, or null.</summary>
        public MasterDataReference? Department { get; init; }

        /// <summary>Language, e.g. "de" or "deAT".</summary>
        public string? LanguageCode { get; init; }

        /// <summary>E-mail address.</summary>
        public string? Email { get; init; }

        /// <summary>Id in Office 365.</summary>
        public string? Office365Id { get; init; }
    }
}
