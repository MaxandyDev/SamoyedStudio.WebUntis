namespace WebUntis.Platform.Domain.Entities.Exams
{
    /// <summary>Link to a lesson or a person.</summary>
    public sealed class ExamReference
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternalId { get; init; }
    }
}
