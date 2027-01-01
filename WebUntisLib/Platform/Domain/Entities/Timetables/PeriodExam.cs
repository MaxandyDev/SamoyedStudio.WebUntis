namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Exam that takes place in a period.</summary>
    public sealed class PeriodExam
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Kind of the exam.</summary>
        public string? Type { get; init; }

        /// <summary>Name of the exam.</summary>
        public string? Name { get; init; }

        /// <summary>Invigilators.</summary>
        public IReadOnlyList<PeriodResource> Teachers { get; init; } = Array.Empty<PeriodResource>();

        /// <summary>Student group, or null.</summary>
        public PeriodResource? StudentGroup { get; init; }

        /// <summary>Students.</summary>
        public IReadOnlyList<PeriodResource> Students { get; init; } = Array.Empty<PeriodResource>();
    }
}
