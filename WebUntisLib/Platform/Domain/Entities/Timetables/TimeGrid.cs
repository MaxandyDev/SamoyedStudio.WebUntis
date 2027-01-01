namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Time grid, i.e. the daily start and end times of the lessons.</summary>
    public sealed class TimeGrid
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Slots of all weekdays.</summary>
        public IReadOnlyList<TimeGridSlot> TimeGridSlots { get; init; } = Array.Empty<TimeGridSlot>();
    }
}
