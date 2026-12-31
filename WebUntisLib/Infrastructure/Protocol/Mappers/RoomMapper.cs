using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class RoomMapper
    {
        public static Room Map(RoomDto dto) =>
            new Room(dto.Id, dto.Name, dto.LongName, dto.ForeColor, dto.BackColor);
    }
}
