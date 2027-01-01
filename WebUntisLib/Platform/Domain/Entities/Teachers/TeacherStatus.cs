namespace WebUntis.Platform.Domain.Entities.Teachers
{
    /// <summary>Status of a teacher, e.g. part-time.</summary>
    public sealed class TeacherStatus
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name.</summary>
        public string? ShortName { get; init; }

        /// <summary>Long name.</summary>
        public string? LongName { get; init; }

        /// <summary>First day, or null.</summary>
        public DateOnly? From { get; init; }

        /// <summary>Last day, or null.</summary>
        public DateOnly? To { get; init; }
    }
}
