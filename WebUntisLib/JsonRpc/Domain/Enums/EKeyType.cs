namespace WebUntis.JsonRpc.Domain.Enums
{
    /// <summary>How to resolve an element id in customizable timetable requests.</summary>
    public enum EKeyType
    {
        /// <summary>Internal WebUntis id (default).</summary>
        Id,

        /// <summary>Short name.</summary>
        Name,

        /// <summary>External key.</summary>
        ExternalKey
    }
}
