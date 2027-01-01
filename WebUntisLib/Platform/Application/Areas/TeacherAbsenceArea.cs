using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Application.Queries;
using WebUntis.Platform.Domain.Entities.TeacherAbsences;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="ITeacherAbsenceArea"/>.</summary>
    internal sealed class TeacherAbsenceArea : ITeacherAbsenceArea
    {
        private const string Resource = "teacher-absence";

        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public TeacherAbsenceArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<List<TeacherAbsence>> GetAllAsync(TeacherAbsenceQuery? query = null, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: teacher absences", () => _rest.SendAsync<List<TeacherAbsence>>(
                (query ?? new TeacherAbsenceQuery()).AddTo(ApiRequest.Get(PlatformPath.V1(Resource))).Unwrap("absences"), ct));

        public Task<TeacherAbsence> GetAsync(long id, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: teacher absence", () => _rest.SendAsync<TeacherAbsence>(ApiRequest.Get(PathOf(id)), ct));

        public Task<TeacherAbsence> CreateAsync(long teacherId, TeacherAbsenceInput absence, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: teacher absence, create", () =>
            {
                Check(absence);
                return _rest.SendAsync<TeacherAbsence>(ApiRequest.Post(PlatformPath.V1(Resource),
                    new { teacherId, absence.Start, absence.End, absence.ReasonId, absence.Note }), ct);
            });

        public Task<TeacherAbsence> UpdateAsync(long id, TeacherAbsenceInput absence, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: teacher absence, update", () =>
            {
                Check(absence);
                return _rest.SendAsync<TeacherAbsence>(ApiRequest.Put(PathOf(id), absence), ct);
            });

        public Task<TeacherAbsence> DeleteAsync(long id, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: teacher absence, delete", () => _rest.SendAsync<TeacherAbsence>(ApiRequest.Delete(PathOf(id)), ct));

        public Task<List<TeacherAbsenceReason>> GetReasonsAsync(bool includeDeleted = false, DateTimeOffset? changedAfter = null, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: teacher absence reasons", () => _rest.SendAsync<List<TeacherAbsenceReason>>(
                ApiRequest.Get(PlatformPath.V1("teacher-absence-reason"))
                    .With("includeDeleted", ApiFormat.Flag(includeDeleted))
                    .With("dateLastModified", ApiFormat.Utc(changedAfter))
                    .Unwrap("absences"), ct));

        private static string PathOf(long id) => PlatformPath.V1($"{Resource}/{ApiFormat.Number(id)}");

        private static void Check(TeacherAbsenceInput absence)
        {
            ArgumentNullException.ThrowIfNull(absence);
            if (absence.End < absence.Start)
                throw new ArgumentException("The end must not be before the start.", nameof(absence));
        }
    }
}
