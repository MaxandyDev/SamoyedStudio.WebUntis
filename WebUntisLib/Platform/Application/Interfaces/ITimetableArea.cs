using WebUntis.Platform.Application.Queries;
using WebUntis.Platform.Domain.Entities.Timetables;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>Timetables including substitutions, cancellations and room changes.</summary>
    public interface ITimetableArea
    {
        /// <summary>Returns a timetable.</summary>
        /// <param name="query">Period of time and elements.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The periods and the names of all elements that occur in them.</returns>
        Task<Timetable> GetAsync(TimetableQuery query, CancellationToken ct = default);

        /// <summary>Returns certain periods in their original and current state. All have to be in the same school year.</summary>
        /// <param name="periodIds">Ids of 1 to 50 periods.</param>
        /// <param name="includeStudents">true also returns the students.</param>
        /// <param name="changedAfter">Only periods that were changed after this time, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The periods and the names of all elements that occur in them.</returns>
        Task<Timetable> GetPeriodsAsync(IEnumerable<long> periodIds, bool includeStudents = false, DateTimeOffset? changedAfter = null, CancellationToken ct = default);

        /// <summary>
        /// Returns the ids of deleted periods. For a synchronization, call it with the same time as
        /// <see cref="GetAsync"/> and only move this time forward if both calls were successful.
        /// </summary>
        /// <param name="changedAfter">Only periods that were deleted after this time.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Ids of the deleted periods.</returns>
        Task<List<long>> GetDeletedPeriodsAsync(DateTimeOffset changedAfter, CancellationToken ct = default);
    }
}
