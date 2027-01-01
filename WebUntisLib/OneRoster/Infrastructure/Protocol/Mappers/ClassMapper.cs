using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Domain.Enums;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;

namespace WebUntis.OneRoster.Infrastructure.Protocol.Mappers
{
    internal static class ClassMapper
    {
        public static RosterClass Map(ClassDto dto) => new()
        {
            SourcedId = dto.SourcedId ?? "",
            Status = CommonMapper.ToEnum<ERecordStatus>(dto.Status),
            LastModified = dto.DateLastModified,
            Metadata = CommonMapper.ToMetadata(dto.Metadata),
            Title = dto.Title,
            ClassCode = dto.ClassCode,
            ClassType = CommonMapper.ToEnum<EClassType>(dto.ClassType),
            Location = dto.Location,
            Grades = CommonMapper.ToTexts(dto.Grades),
            Subjects = CommonMapper.ToTexts(dto.Subjects),
            SubjectCodes = CommonMapper.ToTexts(dto.SubjectCodes),
            Periods = CommonMapper.ToTexts(dto.Periods),
            Course = CommonMapper.ToReference(dto.Course),
            School = CommonMapper.ToReference(dto.School),
            Terms = CommonMapper.ToReferences(dto.Terms)
        };
    }
}
