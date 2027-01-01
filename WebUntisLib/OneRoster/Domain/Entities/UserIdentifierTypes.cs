namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>Kinds of ids that WebUntis assigns to users.</summary>
    public static class UserIdentifierTypes
    {
        /// <summary>Hashed id of the user. Globally unique.</summary>
        public const string Uuid = "uuid";

        /// <summary>Internal id of the user.</summary>
        public const string Id = "id";

        /// <summary>External id of the user.</summary>
        public const string ExternalUserId = "external-user-id";

        /// <summary>
        /// Internal id of the person in the master data. Only unique together with the role: a student and a teacher can
        /// have the same person id.
        /// </summary>
        public const string PersonId = "person-id";

        /// <summary>External id of the person in the master data. Only unique together with the role.</summary>
        public const string ExternalPersonId = "external-person-id";

        /// <summary>Short name of the person. Only unique together with the role.</summary>
        public const string ShortName = "short-name";

        /// <summary>National id of the person.</summary>
        public const string NationalId = "national-id";
    }
}
