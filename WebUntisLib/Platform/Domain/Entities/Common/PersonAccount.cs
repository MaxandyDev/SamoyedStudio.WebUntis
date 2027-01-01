namespace WebUntis.Platform.Domain.Entities.Common
{
    /// <summary>User account that belongs to a person.</summary>
    public sealed record PersonAccount
    {
        /// <summary>Internal id of the user.</summary>
        public long? Id { get; init; }

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>Login name. Unique and required for writing.</summary>
        public string? Name { get; init; }

        /// <summary>External id of the user. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Language, e.g. "de".</summary>
        public string? LanguageCode { get; init; }

        /// <summary>E-mail address.</summary>
        public string? Email { get; init; }

        /// <summary>Id in Office 365.</summary>
        public string? Office365Id { get; init; }

        /// <summary>Shows whether the account is enabled. The default value of the server for new accounts is true.</summary>
        public bool? Enabled { get; init; }

        /// <summary>Unique id of the user, which the server assigns. This is also the id of the user in OneRoster.</summary>
        public string? ExternUuid { get; init; }

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type.</returns>
        public override string ToString() => nameof(PersonAccount);
    }
}
