using WebUntis.Platform.Domain.Entities.Common;

namespace WebUntis.Platform.Domain.Entities.Lessons
{
    /// <summary>Lesson, i.e. a subject that certain teachers teach to certain students. Also contains students without a user account.</summary>
    public sealed class Lesson
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Lesson number in WebUntis.</summary>
        public long? LessonNo { get; init; }

        /// <summary>Lesson number in Untis. Only set for imported lessons.</summary>
        public long? LectureId { get; init; }

        /// <summary>First day.</summary>
        public DateOnly? Start { get; init; }

        /// <summary>Last day.</summary>
        public DateOnly? End { get; init; }

        /// <summary>Name consisting of classes, student groups and subjects.</summary>
        public string? DisplayName { get; init; }

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>School classes.</summary>
        public IReadOnlyList<MasterDataReference> Classes { get; init; } = Array.Empty<MasterDataReference>();

        /// <summary>Subjects.</summary>
        public IReadOnlyList<MasterDataReference> Subjects { get; init; } = Array.Empty<MasterDataReference>();

        /// <summary>Teachers.</summary>
        public IReadOnlyList<LessonPerson> Teachers { get; init; } = Array.Empty<LessonPerson>();

        /// <summary>Students.</summary>
        public IReadOnlyList<LessonStudent> Students { get; init; } = Array.Empty<LessonStudent>();

        /// <summary>Student groups.</summary>
        public IReadOnlyList<MasterDataReference> StudentGroups { get; init; } = Array.Empty<MasterDataReference>();

        /// <summary>Planned number of periods per week.</summary>
        public int? PeriodsPerWeek { get; init; }
    }
}
