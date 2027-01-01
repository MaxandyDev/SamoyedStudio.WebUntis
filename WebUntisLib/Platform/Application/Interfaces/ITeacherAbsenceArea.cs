using WebUntis.Platform.Domain.Entities.TeacherAbsences;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>Absences of teachers.</summary>
    public interface ITeacherAbsenceArea
    {
        /// <summary>Returns the reasons for absences.</summary>
        /// <param name="includeDeleted">true also returns deleted reasons. Unused ones are removed completely by WebUntis.</param>
        /// <param name="changedAfter">Only reasons that were changed after this time, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The reasons.</returns>
        Task<List<TeacherAbsenceReason>> GetReasonsAsync(bool includeDeleted = false, DateTimeOffset? changedAfter = null, CancellationToken ct = default);
    }
}
