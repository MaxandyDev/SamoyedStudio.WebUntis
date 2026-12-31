using WebUntis.Domain.Entities;
using WebUntis.Domain.Enums;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class SchoolClassMapper
    {
        public static SchoolClass Map(SchoolClassDto dto)
        {
            return new SchoolClass(
                dto.Id,
                dto.Name,
                dto.LongName,
                dto.ForeColor,
                dto.BackColor,
                dto.Did,
                dto.TeacherOneId,
                dto.TeacherTwoId
                );
        }
    }
}
