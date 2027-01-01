using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Domain.Enums;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;

namespace WebUntis.OneRoster.Infrastructure.Protocol.Mappers
{
    internal static class UserMapper
    {
        public static User Map(UserDto dto) => new()
        {
            SourcedId = dto.SourcedId ?? "",
            Status = CommonMapper.ToEnum<ERecordStatus>(dto.Status),
            LastModified = dto.DateLastModified,
            Metadata = CommonMapper.ToMetadata(dto.Metadata),
            Username = dto.Username,
            IsEnabled = dto.EnabledUser,
            GivenName = dto.GivenName,
            MiddleName = dto.MiddleName,
            FamilyName = dto.FamilyName,
            Role = CommonMapper.ToEnum<EUserRole>(dto.Role),
            Identifier = dto.Identifier,
            Email = dto.Email,
            Sms = dto.Sms,
            Phone = dto.Phone,
            UserIds = (dto.UserIds ?? new List<UserIdDto?>())
                .Where(i => i != null)
                .Select(i => new UserIdentifier { Type = i!.Type ?? "", Identifier = i.Identifier ?? "" })
                .ToArray(),
            Organizations = CommonMapper.ToReferences(dto.Orgs),
            Agents = CommonMapper.ToReferences(dto.Agents),
            Grades = CommonMapper.ToTexts(dto.Grades)
        };
    }
}
