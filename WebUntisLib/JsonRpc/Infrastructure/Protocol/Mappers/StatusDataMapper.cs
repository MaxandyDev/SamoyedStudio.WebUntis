using System.Collections.Generic;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class StatusDataMapper
    {
        public static StatusData Map(StatusDataDto dto)
        {
            var lessonTypes = MapColorEntries(dto.LessonTypes);
            var codes = MapColorEntries(dto.Codes);
            return new StatusData(lessonTypes, codes);
        }

        private static List<TypeColorInfo> MapColorEntries(List<Dictionary<string, ColorSchemeDto>> entries)
        {
            var result = new List<TypeColorInfo>();
            if (entries == null) return result;

            foreach (var entry in entries)
                foreach (var kv in entry)
                    result.Add(new TypeColorInfo(kv.Key, kv.Value?.ForeColor, kv.Value?.BackColor));

            return result;
        }
    }
}
