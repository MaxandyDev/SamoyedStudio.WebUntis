using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebUntis.Application.Commands;
using WebUntis.Application.Configuration;
using WebUntis.Domain.Entities;
using WebUntis.Domain.Enums;

namespace WebUntis.Application.Interfaces
{
    /// <summary>All functions of the WebUntis client. Use this interface for dependency injection and mocking.</summary>
    public interface IClient
    {
        /// <summary>
        /// Defines what happens when a call fails.
        /// false (default): the error is thrown as an exception.
        /// true: the error is written to the log file and the method returns null, 0 or false, so that the
        /// calling program keeps running. Only a cancellation requested through a CancellationToken is
        /// still reported as <see cref="OperationCanceledException"/>.
        /// </summary>
        bool EnableLogging { get; set; }

        /// <summary>
        /// Complete request URL including the school. Accepts a host name ("school.webuntis.com"),
        /// a base URL ("https://school.webuntis.com/WebUntis") or the complete service URL.
        /// </summary>
        string Server { get; set; }

        /// <summary>School name as in the ?school= parameter of the WebUntis URL. Changes are applied to <see cref="Server"/> immediately.</summary>
        string School { get; set; }

        /// <summary>Changes several log settings at once.</summary>
        /// <param name="configure">Receives the current settings to change them.</param>
        void ConfigureLogging(Action<LoggingOptions> configure);

        /// <summary>Sets the path of the log file.</summary>
        /// <param name="path">Path of the log file.</param>
        void SetLogFilePath(string path);

        /// <summary>Sets the minimum level of log entries.</summary>
        /// <param name="level">Entries below this level are not written.</param>
        void SetLogLevel(ELogLevel level);

        // Session
        /// <summary>Logs in and starts a session. All other methods require an active session.</summary>
        /// <remarks>API method: <c>authenticate</c>.</remarks>
        /// <param name="user">User name.</param>
        /// <param name="password">Password.</param>
        /// <param name="client">Unique name of your application.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The new session.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<SessionInfo> StartSessionAsync(string user, string password, string client, CancellationToken ct = default);

        /// <summary>Ends the session. Call it as soon as possible to release resources on the server.</summary>
        /// <remarks>API method: <c>logout</c>. The session is discarded locally even if the request fails.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>true if the server confirmed the logout.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<bool> LogoutSessionAsync(CancellationToken ct = default);

        // Master data
        /// <summary>Returns all teachers.</summary>
        /// <remarks>API method: <c>getTeachers</c>. Required right: read master data of teachers.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All teachers.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Teacher>> GetTeachersAsync(CancellationToken ct = default);

        /// <summary>Returns all students.</summary>
        /// <remarks>API method: <c>getStudents</c>. Required right: read master data of students.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All students.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Student>> GetStudentsAsync(CancellationToken ct = default);

        /// <summary>Returns the classes of a school year.</summary>
        /// <remarks>API method: <c>getKlassen</c>. Required right: read master data of classes.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <param name="schoolYearId">Id of the <see cref="Schoolyear"/>. Default: current school year.</param>
        /// <returns>All classes of the school year.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<SchoolClass>> GetSchoolClassesAsync(CancellationToken ct = default, int? schoolYearId = null);

        /// <summary>Returns all subjects.</summary>
        /// <remarks>API method: <c>getSubjects</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All subjects.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Subject>> GetSubjectsAsync(CancellationToken ct = default);

        /// <summary>Returns all rooms.</summary>
        /// <remarks>API method: <c>getRooms</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All rooms.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Room>> GetRoomsAsync(CancellationToken ct = default);

        /// <summary>Returns all departments.</summary>
        /// <remarks>API method: <c>getDepartments</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All departments.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Department>> GetDepartmentsAsync(CancellationToken ct = default);

        // Calendar
        /// <summary>Returns all holidays and vacation periods.</summary>
        /// <remarks>API method: <c>getHolidays</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All holidays.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Holiday>> GetHolidaysAsync(CancellationToken ct = default);

        /// <summary>Returns the lesson times of every weekday.</summary>
        /// <remarks>API method: <c>getTimegridUnits</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>One entry per weekday.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<TimegridDay>> GetTimegridAsync(CancellationToken ct = default);

        /// <summary>Returns the colors of lesson types and period codes.</summary>
        /// <remarks>API method: <c>getStatusData</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Colors of lesson types and codes.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<StatusData> GetStatusDataAsync(CancellationToken ct = default);

        /// <summary>Returns the current school year.</summary>
        /// <remarks>API method: <c>getCurrentSchoolyear</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The current school year, or null if the server returns none.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<Schoolyear> GetCurrentSchoolyearAsync(CancellationToken ct = default);

        /// <summary>Returns all available school years.</summary>
        /// <remarks>API method: <c>getSchoolyears</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All school years.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Schoolyear>> GetSchoolyearsAsync(CancellationToken ct = default);

        // Timetable
        /// <summary>Returns the timetable of a class, teacher, subject, room or student. The periods contain ids only.</summary>
        /// <remarks>API method: <c>getTimetable</c>. Required right: view the timetable of the requested element.</remarks>
        /// <param name="elementId">Internal id of the element.</param>
        /// <param name="elementType">Type of the element.</param>
        /// <param name="startDate">First day in the format YYYYMMDD. Default: today.</param>
        /// <param name="endDate">Last day in the format YYYYMMDD. Default: today.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All periods in the date range, in the order of the server.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Period>> GetTimetableAsync(int elementId, EElementType elementType,
            int? startDate = null, int? endDate = null, CancellationToken ct = default);

        /// <summary>Returns a timetable with additional fields such as names, substitution text and period information.</summary>
        /// <remarks>API method: <c>getTimetable</c>. Required right: view the timetable of the requested element.</remarks>
        /// <param name="options">Element, date range and requested fields.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All periods in the date range, in the order of the server.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Period>> GetTimetableCustomizableAsync(
            GetTimetableCustomizableCommand.TimetableCustomizableOptions options, CancellationToken ct = default);

        /// <summary>Returns the timetables of students together with their absences.</summary>
        /// <remarks>API method: <c>getTimetableWithAbsences</c>. Required right: student absences.</remarks>
        /// <param name="startDate">First day in the format YYYYMMDD, e.g. 20250113.</param>
        /// <param name="endDate">Last day in the format YYYYMMDD, e.g. 20250117. Must be in the same school year as <paramref name="startDate"/>.</param>
        /// <param name="students">External keys of the students. Null or empty returns all students. If one of the keys does not exist, the server returns an empty result.</param>
        /// <param name="includeFormerlyActiveStudents">true also returns students who were active in the date range but are not active today.</param>
        /// <param name="includeExtraProperties">true fills Counts, Excused, AbsenceId, StudentGroupExternKey, PeriodId and Online.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>One entry per student and period.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<PeriodWithAbsence>> GetTimetableWithAbsencesAsync(int startDate, int endDate,
            List<string> students = null, bool includeFormerlyActiveStudents = false,
            bool includeExtraProperties = false, CancellationToken ct = default);

        // Substitutions and exams
        /// <summary>Returns all substitutions, cancellations and other timetable changes.</summary>
        /// <remarks>API method: <c>getSubstitutions</c>. Required right: any timetable view.</remarks>
        /// <param name="startDate">First day in the format YYYYMMDD, e.g. 20250113.</param>
        /// <param name="endDate">Last day in the format YYYYMMDD, e.g. 20250117.</param>
        /// <param name="departmentId">Id of the <see cref="Department"/>. 0 returns all departments.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All changes in the date range.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Substitution>> GetSubstitutionsAsync(int startDate, int endDate, int departmentId = 0,
            CancellationToken ct = default);

        /// <summary>Returns all exams of one type.</summary>
        /// <remarks>API method: <c>getExams</c>. Required right: read examinations.</remarks>
        /// <param name="examTypeId">Id of the <see cref="ExamType"/>.</param>
        /// <param name="startDate">First day in the format YYYYMMDD, e.g. 20250113.</param>
        /// <param name="endDate">Last day in the format YYYYMMDD, e.g. 20250117.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All exams in the date range.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<Exam>> GetExamsAsync(int examTypeId, int startDate, int endDate, CancellationToken ct = default);

        /// <summary>Returns all exam types.</summary>
        /// <remarks>API method: <c>getExamTypes</c>. Required right: read exam types.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All exam types.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<ExamType>> GetExamTypesAsync(CancellationToken ct = default);

        // Class register
        /// <summary>Returns the class register events of all students.</summary>
        /// <remarks>API method: <c>getClassregEvents</c>. Required right: read class register events.</remarks>
        /// <param name="startDate">First day in the format YYYYMMDD, e.g. 20250113.</param>
        /// <param name="endDate">Last day in the format YYYYMMDD, e.g. 20250117. Must be in the same school year as <paramref name="startDate"/>.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All events in the date range.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<ClassregEvent>> GetClassregEventsAsync(int startDate, int endDate, CancellationToken ct = default);

        /// <summary>Returns the class register events of one student or one class.</summary>
        /// <remarks>API method: <c>getClassregEvents</c>. Required right: class register events.</remarks>
        /// <param name="startDate">First day in the format YYYYMMDD, e.g. 20250113.</param>
        /// <param name="endDate">Last day in the format YYYYMMDD, e.g. 20250117.</param>
        /// <param name="elementId">Internal id, name or external key, matching <paramref name="keyType"/>.</param>
        /// <param name="elementType"><see cref="EElementType.Student"/> or <see cref="EElementType.Klasse"/>.</param>
        /// <param name="keyType">Meaning of <paramref name="elementId"/>.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All events of the element in the date range.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<ClassregEvent>> GetClassregEventsForElementAsync(int startDate, int endDate,
            object elementId, EElementType elementType, EKeyType keyType = EKeyType.Id, CancellationToken ct = default);

        /// <summary>Returns the categories (reasons) of class register events.</summary>
        /// <remarks>API method: <c>getClassregCategories</c>. Required right: class register.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All categories.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<ClassregCategory>> GetClassregCategoriesAsync(CancellationToken ct = default);

        /// <summary>Returns the groups of class register categories.</summary>
        /// <remarks>API method: <c>getClassregCategoryGroups</c>. Required right: class register.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All groups.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<List<ClassregCategoryGroup>> GetClassregCategoryGroupsAsync(CancellationToken ct = default);

        // Persons and import
        /// <summary>Searches the internal id of a teacher or student by name.</summary>
        /// <remarks>API method: <c>getPersonId</c>.</remarks>
        /// <param name="type">Type of the person.</param>
        /// <param name="surname">Surname.</param>
        /// <param name="foreName">First name.</param>
        /// <param name="dateOfBirth">Date of birth in the format YYYYMMDD. 0 if unknown.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Id of the person, or 0 if nobody was found. With <see cref="EnableLogging"/> a failed request also returns 0.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<int> GetPersonIdAsync(EPersonType type, string surname, string foreName, int dateOfBirth = 0,
            CancellationToken ct = default);

        /// <summary>Returns the time of the last import from Untis exactly as the server sends it.</summary>
        /// <remarks>API method: <c>getLatestImportTime</c>. <see cref="GetLatestImportDateTimeAsync"/> converts the value.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Unix timestamp. The API does not define whether it is given in seconds or milliseconds.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<long> GetLatestImportTimeAsync(CancellationToken ct = default);

        /// <summary>Returns the time of the last import from Untis. Seconds and milliseconds are recognized automatically.</summary>
        /// <remarks>API method: <c>getLatestImportTime</c>.</remarks>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Time in UTC. default(DateTime) if an error was logged instead of thrown.</returns>
        /// <exception cref="WebUntis.Domain.Exceptions.WebUntisException">The request failed and <see cref="EnableLogging"/> is false.</exception>
        Task<DateTime> GetLatestImportDateTimeAsync(CancellationToken ct = default);
    }
}
