using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Single period of a timetable. A double period consists of two periods. All times are in the time zone of the school.</summary>
    public sealed class Period
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Internal id of the lesson.</summary>
        public long? LessonId { get; init; }

        /// <summary>External id of the lesson.</summary>
        public string? LessonExternKey { get; init; }

        /// <summary>Title of the lesson.</summary>
        public string? LessonText { get; init; }

        /// <summary>Purpose of the booking or description of the lesson.</summary>
        public string? LessonInfo { get; init; }

        /// <summary>Text that students can see, or description of the exam.</summary>
        public string? NotesAll { get; init; }

        /// <summary>Text about the substitution.</summary>
        public string? SubstitutionText { get; init; }

        /// <summary>Time of the last change.</summary>
        public DateTime? Modified { get; init; }

        /// <summary>Start.</summary>
        public DateTime Start { get; init; }

        /// <summary>End.</summary>
        public DateTime End { get; init; }

        /// <summary>Kind of the period.</summary>
        public EPeriodType Type { get; init; }

        /// <summary>State compared with the base timetable.</summary>
        public EPeriodStatus Status { get; init; }

        /// <summary>Outdated, use <see cref="SourcePeriod"/> and <see cref="DestinationPeriod"/>.</summary>
        public long? RelatedPeriod { get; init; }

        /// <summary>For moved periods: id of the period before it was moved.</summary>
        public long? SourcePeriod { get; init; }

        /// <summary>For moved periods: id of the period after it was moved.</summary>
        public long? DestinationPeriod { get; init; }

        /// <summary>For moved periods: id of the period in the base timetable.</summary>
        public long? InitialPeriod { get; init; }

        /// <summary>Special features.</summary>
        public IReadOnlyList<EPeriodIcon> Icons { get; init; } = Array.Empty<EPeriodIcon>();

        /// <summary>Id of the time grid.</summary>
        public long? TimegridId { get; init; }

        /// <summary>Position in the time grid: "1" is slot 1, "1-2" are slots 1 and 2, "1/2" is the break between them, "-" is outside.</summary>
        public string? UnitOfDay { get; init; }

        /// <summary>Exam, or null.</summary>
        public PeriodExam? Exam { get; init; }

        /// <summary>Departments.</summary>
        public IReadOnlyList<PeriodResource> Departments { get; init; } = Array.Empty<PeriodResource>();

        /// <summary>School classes.</summary>
        public IReadOnlyList<PeriodResource> Classes { get; init; } = Array.Empty<PeriodResource>();

        /// <summary>Student groups.</summary>
        public IReadOnlyList<PeriodResource> StudentGroups { get; init; } = Array.Empty<PeriodResource>();

        /// <summary>Students. Only filled if they were requested.</summary>
        public IReadOnlyList<PeriodResource> Students { get; init; } = Array.Empty<PeriodResource>();

        /// <summary>Subjects.</summary>
        public IReadOnlyList<PeriodResource> Subjects { get; init; } = Array.Empty<PeriodResource>();

        /// <summary>Rooms.</summary>
        public IReadOnlyList<PeriodResource> Rooms { get; init; } = Array.Empty<PeriodResource>();

        /// <summary>Teachers.</summary>
        public IReadOnlyList<PeriodResource> Teachers { get; init; } = Array.Empty<PeriodResource>();

        /// <summary>Shows whether the period does not take place.</summary>
        public bool IsCancelled => Status == EPeriodStatus.Cancelled;
    }
}
