using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class ClassregCategoryMapper
    {
        public static ClassregCategory Map(ClassregCategoryDto dto) =>
            new ClassregCategory(dto.Id, dto.Name, dto.LongName, dto.GroupId);
    }
}
