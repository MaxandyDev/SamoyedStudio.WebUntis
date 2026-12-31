using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class SubjectMapper
    {
        public static Subject Map(SubjectDto dto) =>
            new Subject(dto.Id, dto.Name, dto.LongName, dto.ForeColor, dto.BackColor);
    }
}
