using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class DepartmentMapper
    {
        public static Department Map(DepartmentDto dto) =>
            new Department(dto.Id, dto.Name, dto.LongName);
    }
}
