using WebUntis.Common.Domain.Enums;

namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>Gender.</summary>
    [LowerCaseNames]
    public enum EGender
    {
        /// <summary>The server sent a value that this library does not know. It cannot be sent to the server.</summary>
        Unknown,

        /// <summary>Female.</summary>
        Female,

        /// <summary>Male.</summary>
        Male,

        /// <summary>Intersex or diverse.</summary>
        Inter
    }
}
