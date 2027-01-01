namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>State of an exam.</summary>
    public enum EExamStatus
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>Takes place.</summary>
        Regular,

        /// <summary>Was cancelled.</summary>
        Cancelled
    }
}
