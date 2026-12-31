using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class StudentMapper
    {
        public static Student Map(StudentDto dto) =>
            new Student(dto.Id, dto.Key, dto.Name, dto.ForeName, dto.LongName, dto.Gender);
    }
}
