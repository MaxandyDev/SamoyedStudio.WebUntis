using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Domain.Enums;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;

namespace WebUntis.OneRoster.Infrastructure.Protocol.Mappers
{
    internal static class EnrollmentMapper
    {
        public static Enrollment Map(EnrollmentDto dto) => new()
        {
            SourcedId = dto.SourcedId ?? "",
            Status = CommonMapper.ToEnum<ERecordStatus>(dto.Status),
            LastModified = dto.DateLastModified,
            Metadata = CommonMapper.ToMetadata(dto.Metadata),
            User = CommonMapper.ToReference(dto.User),
            Class = CommonMapper.ToReference(dto.Class),
            School = CommonMapper.ToReference(dto.School),
            Role = CommonMapper.ToEnum<EUserRole>(dto.Role),
            IsPrimary = dto.Primary,
            BeginDate = dto.BeginDate,
            EndDate = dto.EndDate
        };
    }
}
