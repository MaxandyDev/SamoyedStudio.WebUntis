namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Name and color of a subject.</summary>
    public sealed class TimetableSubject : TimetableElement
    {
        /// <summary>Color in the format #RRGGBB, or null.</summary>
        public string? Color { get; init; }
    }
}
