using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Domain.Enums;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;

namespace WebUntis.OneRoster.Infrastructure.Protocol.Mappers
{
    internal static class OrganizationMapper
    {
        public static Organization Map(OrganizationDto dto) => new()
        {
            SourcedId = dto.SourcedId ?? "",
            Status = CommonMapper.ToEnum<ERecordStatus>(dto.Status),
            LastModified = dto.DateLastModified,
            Metadata = CommonMapper.ToMetadata(dto.Metadata),
            Name = dto.Name,
            Type = CommonMapper.ToEnum<EOrganizationType>(dto.Type),
            Identifier = dto.Identifier,
            Parent = CommonMapper.ToReference(dto.Parent),
            Children = CommonMapper.ToReferences(dto.Children)
        };
    }
}
