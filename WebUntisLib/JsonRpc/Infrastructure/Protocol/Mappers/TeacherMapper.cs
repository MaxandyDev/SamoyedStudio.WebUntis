using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class TeacherMapper
    {
        public static Teacher Map(TeacherDto dto)
        {
            return new Teacher(dto.Id, dto.Name, dto.ForeName, dto.LongName, dto.ForeColor, dto.BackColor);
        }
    }
}