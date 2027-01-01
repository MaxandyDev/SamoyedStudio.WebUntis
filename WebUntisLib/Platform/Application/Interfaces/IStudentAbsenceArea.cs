using WebUntis.Platform.Domain.Entities.StudentAbsences;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>
    /// Absences of students from the class register. If the school does not use this module, the calls result in an
    /// exception with HTTP status 404.
    /// </summary>
    public interface IStudentAbsenceArea
    {
        /// <summary>Returns the absences of certain students as they were entered.</summary>
        /// <param name="studentIds">Internal ids of 1 to 1000 students.</param>
        /// <param name="start">Start in the time zone of the school.</param>
        /// <param name="end">End. Must be in the same school year as the start.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The absences.</returns>
        Task<List<StudentAbsence>> GetAsync(IEnumerable<long> studentIds, DateTime start, DateTime end, CancellationToken ct = default);

        /// <summary>Returns totals and single absences of a student.</summary>
        /// <param name="studentExternKey">External id of the student.</param>
        /// <param name="start">Start in the time zone of the school.</param>
        /// <param name="end">End. Must be in the same school year as the start.</param>
        /// <param name="countingOnly">true only includes absences that count.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Totals and single absences.</returns>
        Task<AbsenceReport> GetReportByStudentAsync(string studentExternKey, DateTime start, DateTime end, bool countingOnly = false, CancellationToken ct = default);

        /// <summary>Returns totals and single absences of all students of a class.</summary>
        /// <param name="className">Name of the school class, e.g. "1A".</param>
        /// <param name="start">Start in the time zone of the school.</param>
        /// <param name="end">End. Must be in the same school year as the start.</param>
        /// <param name="countingOnly">true only includes absences that count.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Totals and single absences.</returns>
        Task<AbsenceReport> GetReportByClassAsync(string className, DateTime start, DateTime end, bool countingOnly = false, CancellationToken ct = default);

        /// <summary>
        /// Returns absences in relation to the periods of the lessons. A student, a lesson or both are required.
        /// </summary>
        /// <param name="studentId">Internal id of the student, or null.</param>
        /// <param name="lessonId">Internal id of the lesson, or null.</param>
        /// <param name="start">Start, or null to let the server decide.</param>
        /// <param name="end">End, or null to let the server decide.</param>
        /// <param name="countingOnly">true only includes absences that count.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Lessons and absences.</returns>
        Task<LessonAbsenceReport> GetLessonReportAsync(long? studentId = null, long? lessonId = null, DateTime? start = null, DateTime? end = null, bool countingOnly = false, CancellationToken ct = default);
    }
}
