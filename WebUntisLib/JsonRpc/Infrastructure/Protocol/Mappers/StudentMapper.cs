using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class StudentMapper
    {
        public static Student Map(StudentDto dto) =>
            new Student(dto.Id, dto.Key, dto.Name, dto.ForeName, dto.LongName, dto.Gender);
    }
}
