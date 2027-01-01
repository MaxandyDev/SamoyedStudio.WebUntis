using WebUntis.Common.Application.Clients;
using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Domain.Connection;
using WebUntis.Platform.Application.Areas;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Rooms;
using WebUntis.Platform.Domain.Entities.Subjects;

namespace WebUntis.Platform
{
    /// <summary>
    /// Client for the Untis Platform APIs: timetables, exams, lessons, absences and master data.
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

        /// <summary>Creates a client. The connection is established with the first call.</summary>
        /// <param name="environment">Test environment or live system.</param>
        /// <param name="credentials">Credentials for one school.</param>
        /// <param name="options">Timeout, request limit and proxy, or null for the default values.</param>
        /// <param name="logger">Target for log entries, or null for a log file.</param>
        public PlatformClient(WebUntisEnvironment environment, ApiCredentials credentials, ApiClientOptions? options = null, ILogger? logger = null)
            : base(environment, credentials, options, logger)
        {
            Rooms = new MasterDataArea<Room>(Executor, Rest, PlatformPath.V1("rooms"), "rooms", room => room.Id);
            Subjects = new MasterDataArea<Subject>(Executor, Rest, PlatformPath.V1("subjects"), "subjects", subject => subject.Id);
            Timetable = new TimetableArea(Executor, Rest);
            Exams = new ExamArea(Executor, Rest);
            Lessons = new LessonArea(Executor, Rest);
            StudentAbsences = new StudentAbsenceArea(Executor, Rest);
            TeacherAbsences = new TeacherAbsenceArea(Executor, Rest);
        }
    }
}
