namespace WebUntis.OneRoster.Domain.Enums
{
    /// <summary>State of an entry.</summary>
    public enum ERecordStatus
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>The entry is valid.</summary>
        Active,

        /// <summary>The entry is no longer valid, e.g. a student who has left the school or a lesson that has ended.</summary>
        ToBeDeleted
    }
}
