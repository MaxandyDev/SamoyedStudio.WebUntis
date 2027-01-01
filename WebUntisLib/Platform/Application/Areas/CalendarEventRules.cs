using System.Text.RegularExpressions;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Inputs;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Rules for events. The server only answers with status 400 and does not tell which one was violated.</summary>
    internal static class CalendarEventRules
    {
        private static readonly Regex Color = new("^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})\\z", RegexOptions.CultureInvariant);

        public static void Check(CalendarEventChanges changes)
        {
            ArgumentNullException.ThrowIfNull(changes);

            CalendarEventInput[] events = changes.Add.Concat(changes.Update).ToArray();
            if (events.Length == 0 && changes.Delete.Count == 0)
                throw new ArgumentException("There are no changes.", nameof(changes));

            foreach (CalendarEventInput item in events)
                Check(item);

            foreach (string id in changes.Delete)
                TextRules.CheckRequired(id, 255, "Id of a deleted event");

            string? duplicate = events.Select(e => e.EventId).Concat(changes.Delete).GroupBy(id => id).FirstOrDefault(g => g.Count() > 1)?.Key;
            if (duplicate != null)
                throw new ArgumentException($"The event '{duplicate}' occurs more than once. Use several audiences for several groups.", nameof(changes));
        }

        private static void Check(CalendarEventInput item)
        {
            ArgumentNullException.ThrowIfNull(item);
            TextRules.CheckRequired(item.EventId, 255, nameof(item.EventId));
            TextRules.CheckRequired(item.Summary, 100, nameof(item.Summary));
            TextRules.CheckOptional(item.Description, 2000, nameof(item.Description));
            TextRules.CheckOptional(item.CalendarGroup, 100, nameof(item.CalendarGroup));
            TextRules.CheckOptional(item.Location, 100, nameof(item.Location));
            ArgumentNullException.ThrowIfNull(item.Time);

            if (item.Audiences == null || item.Audiences.Count == 0 || item.Audiences.Contains(null!))
                throw new ArgumentException("An event needs at least one audience.");
            if (item.Location != null && item.LocationId != null)
                throw new ArgumentException("An event can have either a Location or a LocationId.");
            if (item.Color != null && !Color.IsMatch(item.Color))
                throw new ArgumentException("The color must have the format #RRGGBB or #RGB.");
            if (item.Link != null && !(item.Link.IsAbsoluteUri && (item.Link.Scheme == Uri.UriSchemeHttps || item.Link.Scheme == Uri.UriSchemeHttp)))
                throw new ArgumentException("The link must be an absolute address with http or https.");
            TextRules.CheckOptional(item.Link?.AbsoluteUri, 1000, nameof(item.Link));
        }
    }
}
