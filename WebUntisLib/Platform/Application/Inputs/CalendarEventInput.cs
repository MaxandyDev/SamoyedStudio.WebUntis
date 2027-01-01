using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Event that is shown in the timetable.</summary>
    public sealed record CalendarEventInput
    {
        /// <summary>Id of the event in your application, at most 255 characters. Must be unique for all events of the application and the school.</summary>
        public required string EventId { get; init; }

        /// <summary>Time of the event.</summary>
        public required EventTime Time { get; init; }

        /// <summary>People who see the event, at least one group. Several groups are possible.</summary>
        public required IReadOnlyList<EventAudience> Audiences { get; init; }

        /// <summary>Short title, at most 100 characters.</summary>
        public required string Summary { get; init; }

        /// <summary>Description, at most 2000 characters. Can contain several lines and links.</summary>
        public string? Description { get; init; }

        /// <summary>State, or null.</summary>
        public ECalendarEventStatus? Status { get; init; }

        /// <summary>Name of the calendar group in your application, at most 100 characters.</summary>
        public string? CalendarGroup { get; init; }

        /// <summary>Color in the format #RRGGBB or #RGB.</summary>
        public string? Color { get; init; }

        /// <summary>Link to the event in your application. Must use http or https.</summary>
        public Uri? Link { get; init; }

        /// <summary>Location as text, at most 100 characters. Not together with <see cref="LocationId"/>.</summary>
        public string? Location { get; init; }

        /// <summary>Internal id of a room. Not together with <see cref="Location"/>.</summary>
        public long? LocationId { get; init; }

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type and id.</returns>
        public override string ToString() => $"{nameof(CalendarEventInput)} {EventId}";
    }
}
