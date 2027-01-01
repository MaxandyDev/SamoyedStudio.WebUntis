namespace WebUntis.Platform.Domain.Entities.Students
{
    /// <summary>Membership of a student in a school class.</summary>
    public sealed class StudentClassAssignment
    {
        /// <summary>Internal id of the class.</summary>
        public long? ClassId { get; init; }

        /// <summary>External id of the class.</summary>
        public string? ClassExternKey { get; init; }

        /// <summary>Short name of the class, e.g. "1A".</summary>
        public string? ClassName { get; init; }

        /// <summary>First day in the class.</summary>
        public DateOnly? StartDate { get; init; }

        /// <summary>Last day in the class, or null.</summary>
        public DateOnly? EndDate { get; init; }
    }
}
