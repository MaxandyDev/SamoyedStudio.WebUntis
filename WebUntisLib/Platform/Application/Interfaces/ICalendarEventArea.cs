using WebUntis.Platform.Application.Inputs;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>
    /// Events of your application in the timetable. The API only accepts events; it cannot read them. Writing requests are
    /// never repeated automatically.
    /// </summary>
    public interface ICalendarEventArea
    {
        /// <summary>Adds, changes and deletes events in one request.</summary>
        /// <param name="changes">Changes.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>true if the changes were accepted, false after a logged error.</returns>
        Task<bool> ApplyAsync(CalendarEventChanges changes, CancellationToken ct = default);

        /// <summary>
        /// Deletes ALL events of your application at this school. This cannot be undone. Use <see cref="ApplyAsync"/> to delete
        /// single events.
        /// </summary>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>true if the events were deleted, false after a logged error.</returns>
        Task<bool> DeleteAllAsync(CancellationToken ct = default);
    }
}
