using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class ExamMapper
    {
        public static Exam Map(ExamDto dto) =>
            new Exam(
                dto.Id,
                dto.Classes,
                dto.Teachers,
                dto.Students,
                dto.Subject,
                ApiDateTimeParser.ParseDate(dto.Date),
                ApiDateTimeParser.ParseTime(dto.StartTime),
                ApiDateTimeParser.ParseTime(dto.EndTime));
    }
}
