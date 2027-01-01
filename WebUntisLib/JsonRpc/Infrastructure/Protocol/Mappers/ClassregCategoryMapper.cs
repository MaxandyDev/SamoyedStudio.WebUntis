using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class ClassregCategoryMapper
    {
        public static ClassregCategory Map(ClassregCategoryDto dto) =>
            new ClassregCategory(dto.Id, dto.Name, dto.LongName, dto.GroupId);
    }
}
