using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class TeacherMapper
    {
        public static Teacher Map(TeacherDto dto)
        {
            return new Teacher(dto.Id, dto.Name, dto.ForeName, dto.LongName, dto.ForeColor, dto.BackColor);
        }
    }
}