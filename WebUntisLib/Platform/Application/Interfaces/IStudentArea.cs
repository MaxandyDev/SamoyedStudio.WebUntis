using WebUntis.Common.Application.Queries;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Entities.Students;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>Students.</summary>
    public interface IStudentArea : IPersonArea<Student, StudentInput>
    {
        /// <summary>
        /// Returns all students, but only their school classes of one school year. Without a school year, the other methods
        /// return the school classes of all school years.
        /// </summary>
        /// <param name="schoolYearId">Internal id of the school year.</param>
        /// <param name="query">Filter, order and page size, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All matching students.</returns>
        Task<List<Student>> GetAllAsync(long schoolYearId, ListQuery? query = null, CancellationToken ct = default);

        /// <summary>Returns one student, but only the school classes of one school year.</summary>
        /// <param name="id">External id of the student.</param>
        /// <param name="schoolYearId">Internal id of the school year.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The student.</returns>
        Task<Student> GetAsync(string id, long schoolYearId, CancellationToken ct = default);
    }
}
