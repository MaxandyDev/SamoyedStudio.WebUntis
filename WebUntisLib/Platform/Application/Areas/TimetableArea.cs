using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Application.Queries;
using WebUntis.Platform.Domain.Entities.Timetables;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="ITimetableArea"/>.</summary>
    internal sealed class TimetableArea : ITimetableArea
    {
        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public TimetableArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<Timetable> GetAsync(TimetableQuery query, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: timetable", () =>
            {
                ArgumentNullException.ThrowIfNull(query);
                return _rest.SendAsync<Timetable>(query.AddTo(ApiRequest.Get(PlatformPath.V3("timetable"))), ct);
            });

        public Task<Timetable> GetPeriodsAsync(IEnumerable<long> periodIds, bool includeStudents = false, DateTimeOffset? changedAfter = null, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: timetable, periods", () =>
            {
                ArgumentNullException.ThrowIfNull(periodIds);

                ApiRequest request = ApiRequest.Get(PlatformPath.V3("timetable/period"))
                    .With("includeStudents", ApiFormat.Flag(includeStudents))
                    .With("dateLastModifiedAfter", ApiFormat.Utc(changedAfter));
                if (!IdParameters.Add(request, "period", periodIds))
                    throw new ArgumentException("At least one period is required.", nameof(periodIds));

                return _rest.SendAsync<Timetable>(request, ct);
            });

        public Task<List<long>> GetDeletedPeriodsAsync(DateTimeOffset changedAfter, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: timetable, deleted periods", () => _rest.SendAsync<List<long>>(
                ApiRequest.Get(PlatformPath.V3("timetable/deleted-periods")).With("dateLastModifiedAfter", ApiFormat.Utc(changedAfter)), ct));
    }
}
