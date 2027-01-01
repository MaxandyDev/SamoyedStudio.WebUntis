using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.StudentAbsences;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="IStudentAbsenceArea"/>.</summary>
    internal sealed class StudentAbsenceArea : IStudentAbsenceArea
    {
        private const int MaximumStudents = 1000;

        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public StudentAbsenceArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<List<StudentAbsence>> GetAsync(IEnumerable<long> studentIds, DateTime start, DateTime end, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: student absences", () =>
            {
                ArgumentNullException.ThrowIfNull(studentIds);

                long[] ids = studentIds.Distinct().ToArray();
                if (ids.Length is 0 or > MaximumStudents)
                    throw new ArgumentException($"The API requires 1 to {MaximumStudents} students.", nameof(studentIds));

                // The API uses POST only because of the length of the list.
                return _rest.SendAsync<List<StudentAbsence>>(ApiRequest.Post(PlatformPath.V1("classreg/students/absences"),
                    new { studentIds = ids, start, end }).AsQuery().Unwrap("studentAbsences"), ct);
            });

        public Task<AbsenceReport> GetReportByStudentAsync(string studentExternKey, DateTime start, DateTime end, bool countingOnly = false, CancellationToken ct = default)
            => GetReportAsync("studentExternKey", studentExternKey, start, end, countingOnly, ct);

        public Task<AbsenceReport> GetReportByClassAsync(string className, DateTime start, DateTime end, bool countingOnly = false, CancellationToken ct = default)
            => GetReportAsync("className", className, start, end, countingOnly, ct);

        public Task<LessonAbsenceReport> GetLessonReportAsync(long? studentId = null, long? lessonId = null, DateTime? start = null, DateTime? end = null, bool countingOnly = false, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: student absences per lesson", () =>
            {
                if (studentId == null && lessonId == null)
                    throw new ArgumentException("The API requires a student or a lesson.");

                return _rest.SendAsync<LessonAbsenceReport>(ApiRequest.Get(PlatformPath.V1("classreg/students/lessonabsences"))
                    .With("studentId", studentId is { } student ? ApiFormat.Number(student) : null)
                    .With("lessonId", lessonId is { } lesson ? ApiFormat.Number(lesson) : null)
                    .With("start", ApiFormat.Local(start))
                    .With("end", ApiFormat.Local(end))
                    .With("countingOnly", ApiFormat.Flag(countingOnly)), ct);
            });

        private Task<AbsenceReport> GetReportAsync(string filterName, string filterValue, DateTime start, DateTime end, bool countingOnly, CancellationToken ct)
            => _executor.QueryAsync("Platform: student absence times", () =>
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(filterValue, filterName);

                return _rest.SendAsync<AbsenceReport>(ApiRequest.Get(PlatformPath.V1("classreg/students/absencetimes"))
                    .With("start", ApiFormat.Local(start))
                    .With("end", ApiFormat.Local(end))
                    .With(filterName, filterValue)
                    .With("countingOnly", ApiFormat.Flag(countingOnly)), ct);
            });
    }
}
