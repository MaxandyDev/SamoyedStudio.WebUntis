using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class DepartmentMapper
    {
        public static Department Map(DepartmentDto dto) =>
            new Department(dto.Id, dto.Name, dto.LongName);
    }
}
