using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class PeriodWithAbsenceMapper
    {
        public static PeriodWithAbsence Map(PeriodWithAbsenceDto dto) =>
            new PeriodWithAbsence(
                ApiDateTimeParser.ParseDate(dto.Date),
                ApiDateTimeParser.ParseTime(dto.StartTime),
                ApiDateTimeParser.ParseTime(dto.EndTime),
                dto.StudentId,
                dto.SubjectId,
                dto.TeacherIds,
                dto.StudentGroup,
                dto.Status,
                dto.AbsenceReason,
                dto.AbsentTime,
                dto.ExcuseStatus,
                dto.User,
                dto.Checked,
                dto.Invalid,
                dto.Counts,
                dto.Excused,
                dto.AbsenceId,
                dto.StudentGroupExternKey,
                dto.PeriodId,
                dto.Online);
    }
}
