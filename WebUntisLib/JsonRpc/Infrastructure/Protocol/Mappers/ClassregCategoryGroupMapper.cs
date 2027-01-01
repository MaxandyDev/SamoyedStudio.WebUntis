using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class ClassregCategoryGroupMapper
    {
        public static ClassregCategoryGroup Map(ClassregCategoryGroupDto dto) =>
            new ClassregCategoryGroup(dto.Id, dto.Name);
    }
}
