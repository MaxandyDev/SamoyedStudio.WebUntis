using WebUntis.Platform.Domain.Entities.Common;
using WebUntis.Platform.Domain.Entities.Students;
using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Data for creating or changing a student. Values that are null are not sent.</summary>
    public sealed record StudentInput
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

        /// <summary>Number of the student in the class.</summary>
        public int? CatalogNumber { get; init; }

        /// <summary>Shows whether the student needs a medical certificate for absences.</summary>
        public bool? AttestationRequirement { get; init; }

        /// <summary>Day from which a medical certificate is required.</summary>
        public DateOnly? AttestationRequirementSince { get; init; }

        /// <summary>Shows whether the student is required by law to attend a school.</summary>
        public bool? CompulsorySchooling { get; init; }

        /// <summary>Shows whether the student is of legal age.</summary>
        public bool? Adult { get; init; }

        /// <summary>Shows whether the student is active.</summary>
        public bool? Active { get; init; }

        /// <summary>First name.</summary>
        public string? Forename { get; init; }

        /// <summary>Gender, or null.</summary>
        public EGender? Gender { get; init; }

        /// <summary>Date of birth.</summary>
        public DateOnly? BirthDate { get; init; }

        /// <summary>First day at the school.</summary>
        public DateOnly? EntryDate { get; init; }

        /// <summary>Last day at the school.</summary>
        public DateOnly? ExitDate { get; init; }

        /// <summary>Free text.</summary>
        public string? Text { get; init; }

        /// <summary>School class that the student is assigned to.</summary>
        public StudentClassInput? ClassAssignment { get; init; }

        /// <summary>Address, or null.</summary>
        public PersonAddress? Address { get; init; }

        /// <summary>User account, or null.</summary>
        public PersonAccount? User { get; init; }

        /// <summary>Attributes that the school has defined itself.</summary>
        public IReadOnlyDictionary<string, string>? StudentAttributes { get; init; }

        /// <summary>
        /// Takes over all current values of a student except the school classes. Use this for updates: Untis does not document whether missing values
        /// remain or are deleted.
        /// </summary>
        /// <param name="student">Current data from the server.</param>
        /// <returns>Input that changes nothing.</returns>
        public static StudentInput FromExisting(Student student) => new()
        {
            Id = student.Id,
            LastName = student.LastName,
            ShortName = student.ShortName,
            ExternKey = student.ExternKey,
            NationalId = student.NationalId,
            CatalogNumber = student.CatalogNumber,
            AttestationRequirement = student.AttestationRequirement,
            AttestationRequirementSince = student.AttestationRequirementSince,
            CompulsorySchooling = student.CompulsorySchooling,
            Adult = student.Adult,
            Active = student.Active,
            Forename = student.Forename,
            Gender = student.Gender,
            BirthDate = student.BirthDate,
            EntryDate = student.EntryDate,
            ExitDate = student.ExitDate,
            Text = student.Text,
            Address = student.Address,
            User = student.User == null ? null : student.User with { DateLastModified = null },
            StudentAttributes = student.StudentAttributes.Count == 0 ? null : student.StudentAttributes
        };

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type and id.</returns>
        public override string ToString() => $"{nameof(StudentInput)} {Id}";
    }
}
