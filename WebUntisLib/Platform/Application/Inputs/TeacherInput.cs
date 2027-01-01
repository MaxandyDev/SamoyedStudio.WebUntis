using WebUntis.Platform.Domain.Entities.Common;
using WebUntis.Platform.Domain.Entities.Teachers;
using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Data for creating or changing a teacher. Values that are null are not sent.</summary>
    public sealed record TeacherInput
    {
        /// <summary>Only for updates: internal id. Must be empty for new entries.</summary>
        public long? Id { get; init; }

        /// <summary>Last name.</summary>
        public required string LastName { get; init; }

        /// <summary>Unique short name.</summary>
        public required string ShortName { get; init; }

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
        public IReadOnlyList<TargetHours>? TargetHoursPerWeek { get; init; }

        /// <summary>Room.</summary>
        public Reference? Room { get; init; }

        /// <summary>Departments.</summary>
        public IReadOnlyList<Reference>? Departments { get; init; }

        /// <summary>Teaching qualifications.</summary>
        public IReadOnlyList<Reference>? TeachingQualifications { get; init; }

        /// <summary>Status.</summary>
        public IReadOnlyList<TeacherStatusInput>? TeacherStatus { get; init; }

        /// <summary>Address, or null.</summary>
        public PersonAddress? Address { get; init; }

        /// <summary>User account, or null.</summary>
        public PersonAccount? User { get; init; }

        /// <summary>
        /// Takes over all current values of a teacher. Use this for updates: Untis does not document whether missing values
        /// remain or are deleted.
        /// </summary>
        /// <param name="teacher">Current data from the server.</param>
        /// <returns>Input that changes nothing.</returns>
        public static TeacherInput FromExisting(Teacher teacher) => new()
        {
            Id = teacher.Id,
            LastName = teacher.LastName,
            ShortName = teacher.ShortName,
            ExternKey = teacher.ExternKey,
            NationalId = teacher.NationalId,
            Forename = teacher.Forename,
            Title = teacher.Title,
            PersonnelNumber = teacher.PersonnelNumber,
            Text = teacher.Text,
            BirthDate = teacher.BirthDate,
            Gender = teacher.Gender,
            EntryDate = teacher.EntryDate,
            ExitDate = teacher.ExitDate,
            RelevantForAccounting = teacher.RelevantForAccounting,
            OtherActivitiesPercentage = teacher.OtherActivitiesPercentage,
            Active = teacher.Active,
            TargetHoursPerWeek = teacher.TargetHoursPerWeek,
            Room = Reference.From(teacher.Room),
            Departments = teacher.Departments.Select(d => Reference.ById(d.Id)).ToArray(),
            TeachingQualifications = teacher.TeachingQualifications.Select(q => Reference.ById(q.Id)).ToArray(),
            TeacherStatus = teacher.TeacherStatus.Select(s => new TeacherStatusInput { Id = s.Id, From = s.From, To = s.To }).ToArray(),
            Address = teacher.Address,
            User = teacher.User == null ? null : teacher.User with { DateLastModified = null }
        };

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type and id.</returns>
        public override string ToString() => $"{nameof(TeacherInput)} {Id}";
    }
}
