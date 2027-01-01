using WebUntis.Platform.Domain.Entities.Common;

namespace WebUntis.Platform.Domain.Entities.Classes
{
    /// <summary>School class, e.g. "1A". Each class belongs to one school year. This is not the same as a OneRoster class.</summary>
    public sealed class SchoolClass
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>Unique short name.</summary>
        public string ShortName { get; init; } = "";

        /// <summary>Internal id of the school year. OneRoster provides the school years as academic sessions with the same id.</summary>
        public long? SchoolyearId { get; init; }

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Long name.</summary>
        public string? LongName { get; init; }

        /// <summary>Alternate name.</summary>
        public string? AlternateName { get; init; }

        /// <summary>Name in the winter semester.</summary>
        public string? NameWinterSemester { get; init; }

        /// <summary>Name in the summer semester.</summary>
        public string? NameSummerSemester { get; init; }

        /// <summary>First day. Can be outside the school year.</summary>
        public DateOnly? From { get; init; }

        /// <summary>Last day. Can be outside the school year.</summary>
        public DateOnly? To { get; init; }

        /// <summary>Shows whether the class is active.</summary>
        public bool? Active { get; init; }

        /// <summary>Free text.</summary>
        public string? Text { get; init; }

        /// <summary>Year of study.</summary>
        public long? ClassLevel { get; init; }

        /// <summary>Number of male students.</summary>
        public int? NumberOfMaleStudents { get; init; }

        /// <summary>Number of female students.</summary>
        public int? NumberOfFemaleStudents { get; init; }

        /// <summary>Shows whether absences have to be checked in the class register.</summary>
        public bool? AbsenceCheck { get; init; }

        /// <summary>Shows whether the teaching content has to be entered in the class register.</summary>
        public bool? TeachingContent { get; init; }

        /// <summary>Department, or null.</summary>
        public MasterDataReference? Department { get; init; }

        /// <summary>Room, or null.</summary>
        public MasterDataReference? Room { get; init; }

        /// <summary>Class teachers. Does not contain the other teachers of the class.</summary>
        public IReadOnlyList<ClassTeacher> ClassTeachers { get; init; } = Array.Empty<ClassTeacher>();
    }
}
