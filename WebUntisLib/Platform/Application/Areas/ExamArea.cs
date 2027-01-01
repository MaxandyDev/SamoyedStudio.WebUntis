using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Exams;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="IExamArea"/>.</summary>
    internal sealed class ExamArea : IExamArea
    {
        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public ExamArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<List<Exam>> GetAllAsync(DateOnly? start = null, DateOnly? end = null, DateTimeOffset? changedAfter = null, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: exams", () => _rest.SendAsync<List<Exam>>(ApiRequest.Get(PlatformPath.V1("exam"))
                .With("start", ApiFormat.Date(start))
                .With("end", ApiFormat.Date(end))
                .With("dateLastModifiedAfter", ApiFormat.Utc(changedAfter))
                .Unwrap("exams"), ct));

        public Task<List<ExamType>> GetTypesAsync(DateTimeOffset? changedAfter = null, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: exam types", () => _rest.SendAsync<List<ExamType>>(ApiRequest.Get(PlatformPath.V1("exam-types"))
                .With("dateLastModifiedAfter", ApiFormat.Utc(changedAfter))
                .Unwrap("examTypes"), ct));
    }
}
