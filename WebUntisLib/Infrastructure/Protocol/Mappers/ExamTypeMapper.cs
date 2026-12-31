using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class ExamTypeMapper
    {
        public static ExamType Map(ExamTypeDto dto) =>
            new ExamType(dto.Id, dto.Name, dto.LongName);
    }
}
