using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class HolidayMapper
    {
        public static Holiday Map(HolidayDto dto) =>
            new Holiday(dto.Id, dto.Name, dto.LongName, ApiDateTimeParser.ParseDate(dto.StartDate), ApiDateTimeParser.ParseDate(dto.EndDate));
    }
}
