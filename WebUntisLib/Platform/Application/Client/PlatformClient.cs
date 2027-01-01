using WebUntis.Common.Application.Clients;
using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Connection;
using WebUntis.Platform.Application.Areas;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Classes;
using WebUntis.Platform.Domain.Entities.LegalGuardians;
using WebUntis.Platform.Domain.Entities.Rooms;
using WebUntis.Platform.Domain.Entities.Subjects;
using WebUntis.Platform.Domain.Entities.Teachers;

namespace WebUntis.Platform
{
    /// <summary>
    /// Client for the Untis Platform APIs: master data, timetables, exams, lessons, absences,
    /// events, messages and push notifications.
    /// It requires credentials of a platform application, not a WebUntis user account.
    /// </summary>
    /// <example>
    /// <code>
    /// using var platform = new PlatformClient(WebUntisEnvironment.Integration, new ApiCredentials(tenantId, clientId, password));
    /// var rooms = await platform.Rooms.GetAllAsync();
    /// </code>
    /// </example>
    public sealed class PlatformClient : ApiClientBase, IPlatformClient
    {
        /// <inheritdoc/>
        public IStudentArea Students { get; }

        /// <inheritdoc/>
        public IPersonArea<Teacher, TeacherInput> Teachers { get; }

        /// <inheritdoc/>
        public IPersonArea<LegalGuardian, LegalGuardianInput> LegalGuardians { get; }

        /// <inheritdoc/>
        public IEditableArea<SchoolClass, SchoolClassInput> Classes { get; }

        /// <inheritdoc/>
        public IUserArea Users { get; }

        /// <inheritdoc/>
        public IMasterDataArea<Room> Rooms { get; }

        /// <inheritdoc/>
        public IMasterDataArea<Subject> Subjects { get; }

        /// <inheritdoc/>
        public ITimetableArea Timetable { get; }

        /// <inheritdoc/>
        public IExamArea Exams { get; }

        /// <inheritdoc/>
        public ILessonArea Lessons { get; }

        /// <inheritdoc/>
        public IStudentAbsenceArea StudentAbsences { get; }

        /// <inheritdoc/>
        public ITeacherAbsenceArea TeacherAbsences { get; }

        /// <inheritdoc/>
        public ICalendarEventArea CalendarEvents { get; }

        /// <inheritdoc/>
        public IMessageArea Messages { get; }

        /// <inheritdoc/>
        public INotificationArea Notifications { get; }

        /// <summary>Creates a client. The connection is established with the first call.</summary>
        /// <param name="environment">Test environment or live system.</param>
        /// <param name="credentials">Credentials for one school.</param>
        /// <param name="options">Timeout, request limit and proxy, or null for the default values.</param>
        /// <param name="logger">Target for log entries, or null for a log file.</param>
        public PlatformClient(WebUntisEnvironment environment, ApiCredentials credentials, ApiClientOptions? options = null, ILogger? logger = null)
            : base(environment, credentials, options, logger)
        {
            Students = new StudentArea(Executor, Rest);
            Teachers = new PersonArea<Teacher, TeacherInput>(Executor, Rest, PlatformPath.V2("teachers"), "teachers", t => ApiFormat.Number(t.Id),
                new EditRules<TeacherInput>(t => t.Id != null,
                    t => t.Id != null || !string.IsNullOrWhiteSpace(t.ExternKey) || !string.IsNullOrWhiteSpace(t.NationalId), "Id, ExternKey, NationalId"));
            LegalGuardians = new PersonArea<LegalGuardian, LegalGuardianInput>(Executor, Rest, PlatformPath.V1("legal-guardians"), "legalGuardians", g => ApiFormat.Number(g.Id),
                new EditRules<LegalGuardianInput>(g => g.Id != null,
                    g => g.Id != null || !string.IsNullOrWhiteSpace(g.ExternKey) || !string.IsNullOrWhiteSpace(g.NationalId), "Id, ExternKey, NationalId"));
            Classes = new EditableArea<SchoolClass, SchoolClassInput>(Executor, Rest, PlatformPath.V2("classes"), "classes", c => ApiFormat.Number(c.Id),
                new EditRules<SchoolClassInput>(c => c.Id != null,
                    c => c.Id != null || !string.IsNullOrWhiteSpace(c.ExternKey) || !string.IsNullOrWhiteSpace(c.ShortName), "Id, ExternKey, ShortName"));
            Users = new UserArea(Executor, Rest);
            Rooms = new MasterDataArea<Room>(Executor, Rest, PlatformPath.V1("rooms"), "rooms", room => ApiFormat.Number(room.Id));
            Subjects = new MasterDataArea<Subject>(Executor, Rest, PlatformPath.V1("subjects"), "subjects", subject => ApiFormat.Number(subject.Id));
            Timetable = new TimetableArea(Executor, Rest);
            Exams = new ExamArea(Executor, Rest);
            Lessons = new LessonArea(Executor, Rest);
            StudentAbsences = new StudentAbsenceArea(Executor, Rest);
            TeacherAbsences = new TeacherAbsenceArea(Executor, Rest);
            CalendarEvents = new CalendarEventArea(Executor, Rest);
            Messages = new MessageArea(Executor, Rest);
            Notifications = new NotificationArea(Executor, Rest);
        }
    }
}
