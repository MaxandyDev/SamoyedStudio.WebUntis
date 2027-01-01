namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Name of an element, e.g. a teacher or a room.</summary>
    public class TimetableElement
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Name as configured in WebUntis.</summary>
        public string DisplayName { get; init; } = "";
    }
}
