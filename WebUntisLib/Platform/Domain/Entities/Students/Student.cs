using WebUntis.Platform.Domain.Entities.Common;
using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Students
{
    /// <summary>Student. Students without a user account are included.</summary>
    public sealed class Student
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

        /// <summary>School classes of the student. Empty in the result of writing methods, see <see cref="ClassAssignment"/>.</summary>
        public IReadOnlyList<StudentClassAssignment> ClassAssignments { get; init; } = Array.Empty<StudentClassAssignment>();

        /// <summary>School class that was assigned. Only set in the result of writing methods.</summary>
        public StudentClassAssignment? ClassAssignment { get; init; }

        /// <summary>Address, or null.</summary>
        public PersonAddress? Address { get; init; }

        /// <summary>User account, or null.</summary>
        public PersonAccount? User { get; init; }

        /// <summary>Attributes that the school has defined itself.</summary>
        public IReadOnlyDictionary<string, string> StudentAttributes { get; init; } = new Dictionary<string, string>();
    }
}
