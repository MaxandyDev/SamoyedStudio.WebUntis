using WebUntis.Common.Domain.Enums;

namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>Role of a user in WebUntis.</summary>
    [LowerCaseNames]
    public enum EUserRole
    {
        /// <summary>The server sent a value that this library does not know. It cannot be sent to the server.</summary>
        Unknown,

        /// <summary>Administrator.</summary>
        Admin,

        /// <summary>Directorate.</summary>
        Directorate,

        /// <summary>Other staff.</summary>
        Staff,

        /// <summary>Student.</summary>
        Student,

        /// <summary>Teacher.</summary>
        Teacher,

        /// <summary>Legal guardian.</summary>
        LegalGuardian,

        /// <summary>Representative of an apprentice, e.g. the training company.</summary>
        ApprenticeRepresentative,

        /// <summary>Other role.</summary>
        Other
    }
}
