using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Enums;
using WebUntis.Platform.Infrastructure.Protocol.Dtos;

namespace WebUntis.Platform.Infrastructure.Protocol.Mappers
{
    internal static class CalendarEventMapper
    {
        public static CalendarUpdateDto Map(CalendarEventChanges changes) => new()
        {
            Add = changes.Add.Count == 0 ? null : changes.Add.SelectMany(Map).ToArray(),
            Update = changes.Update.Count == 0 ? null : changes.Update.SelectMany(Map).ToArray(),
            Delete = changes.Delete.Count == 0 ? null : changes.Delete
        };

        /// <summary>The API expects one entry with the same id and content for each group.</summary>
        private static IEnumerable<CalendarEventDto> Map(CalendarEventInput item) => item.Audiences.Select(audience =>
        {
            (string? elementType, string? userRole) = ToApiNames(audience.Group);
            IReadOnlyList<long>? ids = audience.Ids.Count == 0 ? null : audience.Ids;

            return new CalendarEventDto
            {
                EventId = item.EventId,
                Dates = new CalendarDatesDto
                {
                    StartDate = item.Time.StartDate,
                    EndDate = item.Time.EndDate,
                    StartTime = item.Time.StartTime,
                    EndTime = item.Time.EndTime
                },
                ElementType = elementType,
                ElementIds = elementType == null ? null : ids,
                UserRole = userRole,
                UserIds = userRole == null ? null : ids,
                Status = item.Status,
                Summary = item.Summary,
                Description = item.Description,
                CalendarGroup = item.CalendarGroup,
                Color = item.Color,
                Link = item.Link?.AbsoluteUri,
                Location = item.Location,
                LocationId = item.LocationId
            };
        });

        private static (string? ElementType, string? UserRole) ToApiNames(EEventAudience group) => group switch
        {
            EEventAudience.School => ("SCHOOL", null),
            EEventAudience.Department => ("DEPARTMENT", null),
            EEventAudience.SchoolClass => ("KLASSE", null),
            EEventAudience.StudentGroup => ("STUDENT_GROUP", null),
            EEventAudience.Student => ("STUDENT", null),
            EEventAudience.Teacher => ("TEACHER", null),
            EEventAudience.LegalGuardian => ("LEGAL_GUARDIAN", null),
            EEventAudience.ApprenticeRepresentative => ("APPRENTICE_REPRESENTATIVE", null),
            EEventAudience.Admin => (null, "ADMIN"),
            EEventAudience.Directorate => (null, "DIRECTORATE"),
            EEventAudience.Staff => (null, "STAFF"),
            EEventAudience.Other => (null, "OTHER"),
            _ => throw new ArgumentOutOfRangeException(nameof(group))
        };
    }
}
