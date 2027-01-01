namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>Kind of an absence.</summary>
    public enum EAbsenceType
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>Late arrival.</summary>
        Delay,

        /// <summary>Absence.</summary>
        Absence
    }
}
