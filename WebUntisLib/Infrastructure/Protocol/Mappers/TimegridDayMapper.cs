using System.Collections.Generic;
using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class TimegridDayMapper
    {
        public static TimegridDay Map(TimegridDayDto dto)
        {
            var units = new List<TimeUnit>();
            if (dto.TimeUnits != null)
                foreach (var u in dto.TimeUnits)
                    units.Add(new TimeUnit(ApiDateTimeParser.ParseTime(u.StartTime), ApiDateTimeParser.ParseTime(u.EndTime)));

            return new TimegridDay(dto.Day, units);
        }
    }
}
