using WebUntis.Platform.Domain.Entities.Common;
using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Teachers
{
    /// <summary>Teacher. Teachers without a user account are included.</summary>
    public sealed class Teacher
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>Last name.</summary>
        public string LastName { get; init; } = "";

        /// <summary>Unique short name.</summary>
        public string ShortName { get; init; } = "";

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>National id. Unique.</summary>
        public string? NationalId { get; init; }

        /// <summary>First name.</summary>
        public string? Forename { get; init; }

        /// <summary>Title.</summary>
        public string? Title { get; init; }

        /// <summary>Personnel number.</summary>
        public string? PersonnelNumber { get; init; }

        /// <summary>Free text.</summary>
        public string? Text { get; init; }

        /// <summary>Date of birth.</summary>
        public DateOnly? BirthDate { get; init; }

        /// <summary>Gender, or null.</summary>
        public EGender? Gender { get; init; }

        /// <summary>First day at the school.</summary>
        public DateOnly? EntryDate { get; init; }

        /// <summary>Last day at the school.</summary>
        public DateOnly? ExitDate { get; init; }

        /// <summary>Shows whether the lessons are transferred to the payroll system.</summary>
        public bool? RelevantForAccounting { get; init; }

        /// <summary>Share of other activities in percent, 0 to 100.</summary>
        public int? OtherActivitiesPercentage { get; init; }

        /// <summary>Shows whether the teacher is active.</summary>
        public bool? Active { get; init; }

        /// <summary>Target hours per week.</summary>
        public IReadOnlyList<TargetHours> TargetHoursPerWeek { get; init; } = Array.Empty<TargetHours>();

        /// <summary>Room of the teacher, or null.</summary>
        public MasterDataReference? Room { get; init; }

        /// <summary>Departments.</summary>
        public IReadOnlyList<MasterDataReference> Departments { get; init; } = Array.Empty<MasterDataReference>();

        /// <summary>Teaching qualifications.</summary>
        public IReadOnlyList<MasterDataReference> TeachingQualifications { get; init; } = Array.Empty<MasterDataReference>();

        /// <summary>Status.</summary>
        public IReadOnlyList<TeacherStatus> TeacherStatus { get; init; } = Array.Empty<TeacherStatus>();

        /// <summary>Address, or null.</summary>
        public PersonAddress? Address { get; init; }

        /// <summary>User account, or null.</summary>
        public PersonAccount? User { get; init; }
    }
}
