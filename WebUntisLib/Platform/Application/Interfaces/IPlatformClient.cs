using WebUntis.Common.Application.Interfaces;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Classes;
using WebUntis.Platform.Domain.Entities.LegalGuardians;
using WebUntis.Platform.Domain.Entities.Rooms;
using WebUntis.Platform.Domain.Entities.Subjects;
using WebUntis.Platform.Domain.Entities.Teachers;

namespace WebUntis.Platform
{
    /// <summary>Access to the Untis Platform APIs. Use this interface for dependency injection and tests.</summary>
    public interface IPlatformClient : IWebUntisClient
    {
        /// <summary>Students.</summary>
        IStudentArea Students { get; }

        /// <summary>Teachers.</summary>
        IPersonArea<Teacher, TeacherInput> Teachers { get; }

        /// <summary>Parents and other legal guardians.</summary>
        IPersonArea<LegalGuardian, LegalGuardianInput> LegalGuardians { get; }

        /// <summary>School classes, e.g. "1A".</summary>
        IEditableArea<SchoolClass, SchoolClassInput> Classes { get; }

        /// <summary>User accounts.</summary>
        IUserArea Users { get; }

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

        /// <summary>Events of your application in the timetable.</summary>
        ICalendarEventArea CalendarEvents { get; }

        /// <summary>Messages in WebUntis.</summary>
        IMessageArea Messages { get; }

        /// <summary>Push notifications to mobile devices.</summary>
        INotificationArea Notifications { get; }
    }
}
