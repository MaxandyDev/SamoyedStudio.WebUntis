using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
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
