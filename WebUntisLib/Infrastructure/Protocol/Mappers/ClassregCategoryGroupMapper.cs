using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class ClassregCategoryGroupMapper
    {
        public static ClassregCategoryGroup Map(ClassregCategoryGroupDto dto) =>
            new ClassregCategoryGroup(dto.Id, dto.Name);
    }
}
