using WebUntis.Platform.Domain.Entities.Classes;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Data for creating or changing a school class. Values that are null are not sent.</summary>
    public sealed record SchoolClassInput
    {
        /// <summary>Only for updates: internal id. Must be empty for new entries.</summary>
        public long? Id { get; init; }

        /// <summary>Unique short name.</summary>
        public required string ShortName { get; init; }

        /// <summary>School year.</summary>
        public required SchoolyearInput Schoolyear { get; init; }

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

        /// <summary>Department.</summary>
        public Reference? Department { get; init; }

        /// <summary>Room.</summary>
        public Reference? Room { get; init; }

        /// <summary>Class teachers.</summary>
        public IReadOnlyList<Reference>? ClassTeachers { get; init; }

        /// <summary>
        /// Takes over all current values of a school class. Use this for updates: Untis does not document whether missing values
        /// remain or are deleted.
        /// </summary>
        /// <param name="schoolClass">Current data from the server.</param>
        /// <returns>Input that changes nothing.</returns>
        public static SchoolClassInput FromExisting(SchoolClass schoolClass) => new()
        {
            Id = schoolClass.Id,
            ShortName = schoolClass.ShortName,
            Schoolyear = new SchoolyearInput { Id = schoolClass.SchoolyearId },
            ExternKey = schoolClass.ExternKey,
            LongName = schoolClass.LongName,
            AlternateName = schoolClass.AlternateName,
            NameWinterSemester = schoolClass.NameWinterSemester,
            NameSummerSemester = schoolClass.NameSummerSemester,
            From = schoolClass.From,
            To = schoolClass.To,
            Active = schoolClass.Active,
            Text = schoolClass.Text,
            ClassLevel = schoolClass.ClassLevel,
            NumberOfMaleStudents = schoolClass.NumberOfMaleStudents,
            NumberOfFemaleStudents = schoolClass.NumberOfFemaleStudents,
            AbsenceCheck = schoolClass.AbsenceCheck,
            TeachingContent = schoolClass.TeachingContent,
            Department = Reference.From(schoolClass.Department),
            Room = Reference.From(schoolClass.Room),
            ClassTeachers = schoolClass.ClassTeachers.Select(t => Reference.ById(t.Id)).ToArray()
        };

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type and id.</returns>
        public override string ToString() => $"{nameof(SchoolClassInput)} {Id}";
    }
}
