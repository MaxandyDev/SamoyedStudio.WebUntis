namespace WebUntis.Platform.Domain.Entities.Exams
{
    /// <summary>Kind of exam.</summary>
    public sealed class ExamType
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternalId { get; init; }

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>Short name.</summary>
        public string? Name { get; init; }

        /// <summary>Long name.</summary>
        public string? LongName { get; init; }

        /// <summary>Shows whether the exam is written, or null if the server does not tell.</summary>
        public bool? InWriting { get; init; }
    }
}
