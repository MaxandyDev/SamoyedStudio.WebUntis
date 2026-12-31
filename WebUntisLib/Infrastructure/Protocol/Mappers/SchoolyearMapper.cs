using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class SchoolyearMapper
    {
        public static Schoolyear Map(SchoolyearDto dto) =>
            new Schoolyear(dto.Id, dto.Name, ApiDateTimeParser.ParseDate(dto.StartDate), ApiDateTimeParser.ParseDate(dto.EndDate));
    }
}
