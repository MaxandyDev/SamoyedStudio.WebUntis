using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Application.Queries;
using WebUntis.Platform.Domain.Entities.Lessons;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="ILessonArea"/>.</summary>
    internal sealed class LessonArea : ILessonArea
    {
        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public LessonArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<List<Lesson>> GetAllAsync(DateOnly? start = null, DateOnly? end = null, DateTimeOffset? changedAfter = null, IEnumerable<long>? lessonIds = null, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: lessons", () =>
            {
                ApiRequest request = ApiRequest.Get(PlatformPath.V1("lesson"))
                    .With("start", ApiFormat.Date(start))
                    .With("end", ApiFormat.Date(end))
                    .With("dateLastModifiedAfter", ApiFormat.Utc(changedAfter))
                    .Unwrap("lessons");

                bool hasIds = IdParameters.Add(request, "id", lessonIds ?? Array.Empty<long>());
                if (!hasIds && start == null && end == null && changedAfter == null)
                    throw new ArgumentException("The API requires a start, an end, a time of change or at least one lesson.");

                return _rest.SendAsync<List<Lesson>>(request, ct);
            });
    }
}
