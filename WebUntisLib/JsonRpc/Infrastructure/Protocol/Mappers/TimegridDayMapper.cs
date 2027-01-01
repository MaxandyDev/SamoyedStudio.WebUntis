using System.Collections.Generic;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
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
