namespace WebUntis.Platform.Domain.Entities.Lessons
{
    /// <summary>Teacher of a lesson.</summary>
    public class LessonPerson
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name.</summary>
        public string? ShortName { get; init; }

        /// <summary>First name.</summary>
        public string? FirstName { get; init; }

        /// <summary>Last name.</summary>
        public string? LastName { get; init; }
    }
}
