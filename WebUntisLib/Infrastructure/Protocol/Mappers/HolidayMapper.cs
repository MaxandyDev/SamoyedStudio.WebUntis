using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class HolidayMapper
    {
        public static Holiday Map(HolidayDto dto) =>
            new Holiday(dto.Id, dto.Name, dto.LongName, ApiDateTimeParser.ParseDate(dto.StartDate), ApiDateTimeParser.ParseDate(dto.EndDate));
    }
}
