using WebUntis.Common.Application.Interfaces;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Rooms;
using WebUntis.Platform.Domain.Entities.Subjects;

namespace WebUntis.Platform
{
    /// <summary>Access to the Untis Platform APIs. Use this interface for dependency injection and tests.</summary>
    public interface IPlatformClient : IWebUntisClient
    {
        /// <summary>Rooms.</summary>
        IMasterDataArea<Room> Rooms { get; }

        /// <summary>Subjects.</summary>
        IMasterDataArea<Subject> Subjects { get; }

        /// <summary>Timetables including substitutions, cancellations and room changes.</summary>
        ITimetableArea Timetable { get; }

        /// <summary>Exams.</summary>
        IExamArea Exams { get; }

        /// <summary>Lessons with teachers and students.</summary>
        ILessonArea Lessons { get; }

        /// <summary>Absences of students from the class register.</summary>
        IStudentAbsenceArea StudentAbsences { get; }

        /// <summary>Absences of teachers.</summary>
        ITeacherAbsenceArea TeacherAbsences { get; }
    }
}
