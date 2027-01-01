using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class SubjectMapper
    {
        public static Subject Map(SubjectDto dto) =>
            new Subject(dto.Id, dto.Name, dto.LongName, dto.ForeColor, dto.BackColor);
    }
}
