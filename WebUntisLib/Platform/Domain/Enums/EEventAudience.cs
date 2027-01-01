namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>Group that an event is intended for.</summary>
    public enum EEventAudience
    {
        /// <summary>This value is not permitted.</summary>
        Unknown,

        /// <summary>Whole school.</summary>
        School,

        /// <summary>Departments. Requires ids.</summary>
        Department,

        /// <summary>School classes.</summary>
        SchoolClass,

        /// <summary>Student groups.</summary>
        StudentGroup,

        /// <summary>Students.</summary>
        Student,

        /// <summary>Teachers.</summary>
        Teacher,

        /// <summary>Legal guardians.</summary>
        LegalGuardian,

        /// <summary>Representatives of apprentices.</summary>
        ApprenticeRepresentative,

        /// <summary>Users with the role administrator.</summary>
        Admin,

        /// <summary>Users with the role directorate.</summary>
        Directorate,

        /// <summary>Users with the role staff.</summary>
        Staff,

        /// <summary>Users with another role.</summary>
        Other
    }
}
