using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Domain.Enums;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class PeriodMapper
    {
        public static Period Map(PeriodDto dto)
        {
            return new Period(
                dto.Id,
                ApiDateTimeParser.ParseDate(dto.Date),
                ApiDateTimeParser.ParseTime(dto.StartTime),
                ApiDateTimeParser.ParseTime(dto.EndTime),
                ExtractIds(dto.Klassen),
                ExtractIds(dto.Teachers),
                ExtractIds(dto.Subjects),
                ExtractIds(dto.Rooms),
                ParseLessonType(dto.LessonType),
                ParseCode(dto.Code),
                dto.LessonText,
                dto.StatFlags,
                dto.ActivityType,
                MapElementRefs(dto.Klassen),
                MapElementRefs(dto.Teachers),
                MapElementRefs(dto.Subjects),
                MapElementRefs(dto.Rooms),
                dto.Info,
                dto.SubstitutionText,
                dto.LessonNumber,
                dto.StudentGroup,
                dto.BookingRemark,
                dto.BookingText);
        }

        private static List<int> ExtractIds(List<ElementRefDto> refs)
        {
            // Without "id" in the *Fields options the server sends no id: skip the element instead of returning 0.
            return refs?.Where(r => r.Id.HasValue).Select(r => r.Id.Value).ToList() ?? new List<int>();
        }

        private static List<PeriodElementRef> MapElementRefs(List<ElementRefDto> refs)
        {
            return refs?.ConvertAll(r => new PeriodElementRef(r.Id, r.Name, r.LongName, r.ExternalKey))
                   ?? new List<PeriodElementRef>();
        }

        // The server omits the field for regular lessons.
        private static ELessonType ParseLessonType(string raw)
        {
            switch (raw)
            {
                case "oh": return ELessonType.OfficeHour;
                case "sb": return ELessonType.Standby;
                case "bs": return ELessonType.BreakSupervision;
                case "ex": return ELessonType.Examination;
                default: return ELessonType.Lesson;
            }
        }

        // The server omits the field for regular periods.
        private static EPeriodCode ParseCode(string raw)
        {
            switch (raw)
            {
                case "cancelled": return EPeriodCode.Cancelled;
                case "irregular": return EPeriodCode.Irregular;
                default: return EPeriodCode.Regular;
            }
        }
    }
}