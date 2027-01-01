namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Changes to the events of your application. At least one of the lists must contain entries.</summary>
    public sealed record CalendarEventChanges
    {
        /// <summary>New events that have not been sent before.</summary>
        public IReadOnlyList<CalendarEventInput> Add { get; init; } = Array.Empty<CalendarEventInput>();

        /// <summary>Changed events. Everything that is stored for the id of the event is replaced, including all groups.</summary>
        public IReadOnlyList<CalendarEventInput> Update { get; init; } = Array.Empty<CalendarEventInput>();

        /// <summary>Ids of events to delete.</summary>
        public IReadOnlyList<string> Delete { get; init; } = Array.Empty<string>();
    }
}
