using WebUntis.Common.Application.Clients;
using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Domain.Connection;
using WebUntis.OneRoster.Application.Collections;
using WebUntis.OneRoster.Application.Interfaces;
using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Infrastructure.Protocol;

namespace WebUntis.OneRoster
{
    /// <summary>
    /// Client for the OneRoster 1.1 API of WebUntis: schools, users, lessons, school years and enrollments.
    /// The API is read-only. It requires credentials of a platform application, not a WebUntis user account.
    /// </summary>
    /// <example>
    /// <code>
    /// using var roster = new OneRosterClient(WebUntisEnvironment.Integration, new ApiCredentials(tenantId, clientId, password));
    /// var students = await roster.Students.GetAllAsync();
    /// </code>
    /// </example>
    public sealed class OneRosterClient : ApiClientBase, IOneRosterClient
    {
        /// <inheritdoc/>
        public IOneRosterCollection<Organization> Organizations { get; }

        /// <inheritdoc/>
        public IOneRosterCollection<Organization> Schools { get; }

        /// <inheritdoc/>
        public IOneRosterCollection<User> Users { get; }

        /// <inheritdoc/>
        public IOneRosterPeople Students { get; }

        /// <inheritdoc/>
        public IOneRosterPeople Teachers { get; }

        /// <inheritdoc/>
        public IOneRosterCollection<RosterClass> Classes { get; }

        /// <inheritdoc/>
        public IOneRosterCollection<AcademicSession> AcademicSessions { get; }

        /// <inheritdoc/>
        public IOneRosterEnrollments Enrollments { get; }

        /// <summary>Creates a client. The connection is established with the first call.</summary>
        /// <param name="environment">Test environment or live system.</param>
        /// <param name="credentials">Credentials for one school.</param>
        /// <param name="options">Timeout, request limit and proxy, or null for the default values.</param>
        /// <param name="logger">Target for log entries, or null for a log file.</param>
        public OneRosterClient(WebUntisEnvironment environment, ApiCredentials credentials, ApiClientOptions? options = null, ILogger? logger = null)
            : base(environment, credentials, options, logger)
        {
            var readers = new EntityReaders(Rest);

            Organizations = new OneRosterCollection<Organization>(Executor, readers.Organizations, "orgs");
            Schools = new OneRosterCollection<Organization>(Executor, readers.Organizations, "schools");
            Users = new OneRosterCollection<User>(Executor, readers.Users, "users");
            Students = new PeopleCollection(Executor, readers.Users, "students");
            Teachers = new PeopleCollection(Executor, readers.Users, "teachers");
            Classes = new OneRosterCollection<RosterClass>(Executor, readers.Classes, "classes");
            AcademicSessions = new OneRosterCollection<AcademicSession>(Executor, readers.AcademicSessions, "academicSessions");
            Enrollments = new EnrollmentCollection(Executor, readers.Enrollments);
        }
    }
}
