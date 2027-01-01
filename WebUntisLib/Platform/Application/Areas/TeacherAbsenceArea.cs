using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.TeacherAbsences;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="ITeacherAbsenceArea"/>.</summary>
    internal sealed class TeacherAbsenceArea : ITeacherAbsenceArea
    {
        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public TeacherAbsenceArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<List<TeacherAbsenceReason>> GetReasonsAsync(bool includeDeleted = false, DateTimeOffset? changedAfter = null, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: teacher absence reasons", () => _rest.SendAsync<List<TeacherAbsenceReason>>(
                ApiRequest.Get(PlatformPath.V1("teacher-absence-reason"))
                    .With("includeDeleted", ApiFormat.Flag(includeDeleted))
                    .With("dateLastModified", ApiFormat.Utc(changedAfter))
                    .Unwrap("absences"), ct));
    }
}
