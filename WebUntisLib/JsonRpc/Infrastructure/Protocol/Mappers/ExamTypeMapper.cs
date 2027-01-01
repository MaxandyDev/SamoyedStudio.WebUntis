using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    internal static class ExamTypeMapper
    {
        public static ExamType Map(ExamTypeDto dto) =>
            new ExamType(dto.Id, dto.Name, dto.LongName);
    }
}
