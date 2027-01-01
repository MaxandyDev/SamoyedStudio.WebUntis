using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Exams
{
    /// <summary>Exam.</summary>
    public sealed class Exam
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Lesson, or null.</summary>
        public ExamReference? Lesson { get; init; }

        /// <summary>Start in the time zone of the school.</summary>
        public DateTime Start { get; init; }

        /// <summary>End in the time zone of the school.</summary>
        public DateTime End { get; init; }

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>State.</summary>
        public EExamStatus Status { get; init; }

        /// <summary>Id of the kind of exam, see <see cref="Exams.ExamType"/>.</summary>
        public long? ExamType { get; init; }

        /// <summary>Name.</summary>
        public string? ExamName { get; init; }

        /// <summary>Description.</summary>
        public string? ExamText { get; init; }

        /// <summary>Teachers of the class.</summary>
        public IReadOnlyList<ExamReference> Teachers { get; init; } = Array.Empty<ExamReference>();

        /// <summary>Invigilators.</summary>
        public IReadOnlyList<ExamReference> Invigilators { get; init; } = Array.Empty<ExamReference>();

        /// <summary>Students who take the exam.</summary>
        public IReadOnlyList<ExamReference> Students { get; init; } = Array.Empty<ExamReference>();
    }
}
