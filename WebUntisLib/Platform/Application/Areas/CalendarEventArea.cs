using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Infrastructure.Protocol.Mappers;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="ICalendarEventArea"/>.</summary>
    internal sealed class CalendarEventArea : ICalendarEventArea
    {
        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public CalendarEventArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<bool> ApplyAsync(CalendarEventChanges changes, CancellationToken ct = default)
            => _executor.CommandAsync("Platform: calendar events", () =>
            {
                CalendarEventRules.Check(changes);
                return _rest.SendAsync(ApiRequest.Post(PlatformPath.V1("timetable/events"), CalendarEventMapper.Map(changes)), ct);
            });

        public Task<bool> DeleteAllAsync(CancellationToken ct = default)
            => _executor.CommandAsync("Platform: calendar events, delete all",
                () => _rest.SendAsync(ApiRequest.Delete(PlatformPath.V1("timetable/events")), ct));
    }
}
