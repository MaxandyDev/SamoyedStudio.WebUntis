using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Domain.Enums;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;

namespace WebUntis.OneRoster.Infrastructure.Protocol.Mappers
{
    internal static class AcademicSessionMapper
    {
        public static AcademicSession Map(AcademicSessionDto dto) => new()
        {
            SourcedId = dto.SourcedId ?? "",
            Status = CommonMapper.ToEnum<ERecordStatus>(dto.Status),
            LastModified = dto.DateLastModified,
            Metadata = CommonMapper.ToMetadata(dto.Metadata),
            Title = dto.Title,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Type = CommonMapper.ToEnum<EAcademicSessionType>(dto.Type),
            SchoolYear = dto.SchoolYear,
            Parent = CommonMapper.ToReference(dto.Parent),
            Children = CommonMapper.ToReferences(dto.Children)
        };
    }
}
