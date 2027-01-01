using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Queries;
using WebUntis.Platform.Domain.Entities.TeacherAbsences;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>Absences of teachers. Writing requests are never repeated automatically.</summary>
    public interface ITeacherAbsenceArea
    {
        /// <summary>Returns absences.</summary>
        /// <param name="query">Selection, or null for all absences that are not deleted.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The absences.</returns>
        Task<List<TeacherAbsence>> GetAllAsync(TeacherAbsenceQuery? query = null, CancellationToken ct = default);

        /// <summary>Returns one absence. An unknown id results in an exception with HTTP status 404.</summary>
        /// <param name="id">Internal id of the absence.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The absence.</returns>
        Task<TeacherAbsence> GetAsync(long id, CancellationToken ct = default);

        /// <summary>Creates an absence.</summary>
        /// <param name="teacherId">Internal id of the teacher.</param>
        /// <param name="absence">Data of the absence.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The created absence.</returns>
        Task<TeacherAbsence> CreateAsync(long teacherId, TeacherAbsenceInput absence, CancellationToken ct = default);

        /// <summary>
        /// Changes an absence. Load it first and use <see cref="TeacherAbsenceInput.FromExisting"/>, so that no other values get
        /// lost. The teacher cannot be changed.
        /// </summary>
        /// <param name="id">Internal id of the absence.</param>
        /// <param name="absence">New data of the absence.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The changed absence.</returns>
        Task<TeacherAbsence> UpdateAsync(long id, TeacherAbsenceInput absence, CancellationToken ct = default);

        /// <summary>Deletes an absence.</summary>
        /// <param name="id">Internal id of the absence.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The deleted absence.</returns>
        Task<TeacherAbsence> DeleteAsync(long id, CancellationToken ct = default);

        /// <summary>Returns the reasons for absences.</summary>
        /// <param name="includeDeleted">true also returns deleted reasons. Unused ones are removed completely by WebUntis.</param>
        /// <param name="changedAfter">Only reasons that were changed after this time, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The reasons.</returns>
        Task<List<TeacherAbsenceReason>> GetReasonsAsync(bool includeDeleted = false, DateTimeOffset? changedAfter = null, CancellationToken ct = default);
    }
}
