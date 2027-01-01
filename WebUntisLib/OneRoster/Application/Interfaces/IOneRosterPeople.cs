using WebUntis.Common.Application.Queries;
using WebUntis.OneRoster.Domain.Entities;

namespace WebUntis.OneRoster.Application.Interfaces
{
    /// <summary>Students or teachers.</summary>
    public interface IOneRosterPeople : IOneRosterCollection<User>
    {
        /// <summary>Returns all people of a school. Loads as many pages as necessary.</summary>
        /// <param name="schoolId">Id of the school.</param>
        /// <param name="query">Filter, order and page size, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All matching people.</returns>
        Task<List<User>> GetBySchoolAsync(string schoolId, ListQuery? query = null, CancellationToken ct = default);

        /// <summary>
        /// Returns all people of a OneRoster class. This is a lesson and not a school class, see <see cref="RosterClass"/>.
        /// Loads as many pages as necessary.
        /// </summary>
        /// <param name="classId">Id of the lesson.</param>
        /// <param name="query">Filter, order and page size, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All matching people.</returns>
        Task<List<User>> GetByClassAsync(string classId, ListQuery? query = null, CancellationToken ct = default);
    }
}
