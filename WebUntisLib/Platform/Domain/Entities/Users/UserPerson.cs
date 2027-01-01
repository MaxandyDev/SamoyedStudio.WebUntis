namespace WebUntis.Platform.Domain.Entities.Users
{
    /// <summary>Person in the master data that belongs to a user.</summary>
    public sealed class UserPerson
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name.</summary>
        public string? ShortName { get; init; }

        /// <summary>Full name.</summary>
        public string? FullName { get; init; }
    }
}
