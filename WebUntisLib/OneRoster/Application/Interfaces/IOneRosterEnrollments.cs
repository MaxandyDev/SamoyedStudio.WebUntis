using WebUntis.Common.Application.Queries;
using WebUntis.OneRoster.Domain.Entities;

namespace WebUntis.OneRoster.Application.Interfaces
{
    /// <summary>
    /// Participation of students and teachers in lessons. The lists of all enrollments and of a school only contain the
    /// current school year.
    /// </summary>
    public interface IOneRosterEnrollments : IOneRosterCollection<Enrollment>
    {
        /// <summary>Returns all enrollments of a school in the current school year. Loads as many pages as necessary.</summary>
        /// <param name="schoolId">Id of the school.</param>
        /// <param name="query">Filter, order and page size, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All matching enrollments.</returns>
        Task<List<Enrollment>> GetBySchoolAsync(string schoolId, ListQuery? query = null, CancellationToken ct = default);

        /// <summary>Returns all enrollments of a lesson, independent of the school year. Loads as many pages as necessary.</summary>
        /// <param name="schoolId">Id of the school.</param>
        /// <param name="classId">Id of the lesson, see <see cref="RosterClass"/>.</param>
        /// <param name="query">Filter, order and page size, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All matching enrollments.</returns>
        Task<List<Enrollment>> GetByClassAsync(string schoolId, string classId, ListQuery? query = null, CancellationToken ct = default);
    }
}
