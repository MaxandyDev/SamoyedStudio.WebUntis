namespace WebUntis.OneRoster.Domain.Enums
{
    /// <summary>Role of a user.</summary>
    public enum EUserRole
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>Student.</summary>
        Student,

        /// <summary>Teacher.</summary>
        Teacher,

        /// <summary>WebUntis administrator.</summary>
        Administrator,

        /// <summary>Parent or other legal guardian.</summary>
        Parent,

        /// <summary>Other staff, e.g. secretary or directorate.</summary>
        Aide
    }
}
