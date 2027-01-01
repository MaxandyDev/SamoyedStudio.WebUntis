namespace WebUntis.Platform.Domain.Entities.Classes
{
    /// <summary>Class teacher.</summary>
    public sealed class ClassTeacher
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name.</summary>
        public string? ShortName { get; init; }

        /// <summary>Last name.</summary>
        public string? Surname { get; init; }

        /// <summary>First name.</summary>
        public string? Firstname { get; init; }
    }
}
