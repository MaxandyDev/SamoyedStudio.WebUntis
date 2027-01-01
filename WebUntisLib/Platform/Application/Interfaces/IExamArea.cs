using WebUntis.Platform.Domain.Entities.Exams;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>Exams.</summary>
    public interface IExamArea
    {
        /// <summary>Returns exams of one school year.</summary>
        /// <param name="start">First day, or null.</param>
        /// <param name="end">Last day, or null.</param>
        /// <param name="changedAfter">Only exams that were changed after this time, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The exams.</returns>
        Task<List<Exam>> GetAllAsync(DateOnly? start = null, DateOnly? end = null, DateTimeOffset? changedAfter = null, CancellationToken ct = default);

        /// <summary>Returns the kinds of exams.</summary>
        /// <param name="changedAfter">Only kinds that were changed after this time, or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The kinds of exams.</returns>
        Task<List<ExamType>> GetTypesAsync(DateTimeOffset? changedAfter = null, CancellationToken ct = default);
    }
}
