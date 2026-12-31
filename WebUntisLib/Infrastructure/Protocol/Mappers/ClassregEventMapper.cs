using WebUntis.Domain.Entities;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class ClassregEventMapper
    {
        public static ClassregEvent Map(ClassregEventDto dto)
        {
            return new ClassregEvent(
                dto.StudentId,
                dto.Surname,
                dto.ForeName,
                ApiDateTimeParser.ParseDate(dto.Date),
                dto.Subject,
                dto.Reason,
                dto.Text,
                dto.CategoryId,
                dto.EventId,
                dto.LessonId,
                ApiDateTimeParser.ParseTime(dto.Time),
                MapTeachers(dto.Teachers));
        }

        private static ClassregEventTeachers MapTeachers(ClassregEventTeachersDto dto)
        {
            if (dto == null) return null;
            return new ClassregEventTeachers(
                MapTeacherRef(dto.CreateUser),
                MapTeacherRef(dto.UpdateUser));
        }

        private static ClassregEventTeacherRef MapTeacherRef(ClassregEventTeacherRefDto dto)
        {
            if (dto == null) return null;
            return new ClassregEventTeacherRef(dto.Id, dto.Name, dto.ExternalKey);
        }
    }
}
