using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class RoomMapper
    {
        public static Room Map(RoomDto dto) =>
            new Room(dto.Id, dto.Name, dto.LongName, dto.ForeColor, dto.BackColor);
    }
}
