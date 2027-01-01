using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class SchoolyearMapper
    {
        public static Schoolyear Map(SchoolyearDto dto) =>
            new Schoolyear(dto.Id, dto.Name, ApiDateTimeParser.ParseDate(dto.StartDate), ApiDateTimeParser.ParseDate(dto.EndDate));
    }
}
