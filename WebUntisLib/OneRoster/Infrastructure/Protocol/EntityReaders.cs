using WebUntis.Common.Application.Interfaces;
using WebUntis.OneRoster.Application.Interfaces;
using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;
using WebUntis.OneRoster.Infrastructure.Protocol.Mappers;

namespace WebUntis.OneRoster.Infrastructure.Protocol
{
    /// <summary>
    /// Defines how each kind of entry is read. The standard and the Untis documentation use different names around the
    /// data, e.g. "users" or "students" for students, so all of them are accepted.
    /// </summary>
    internal sealed class EntityReaders
    {
        public IEntityReader<Organization> Organizations { get; }
        public IEntityReader<User> Users { get; }
        public IEntityReader<RosterClass> Classes { get; }
        public IEntityReader<AcademicSession> AcademicSessions { get; }
        public IEntityReader<Enrollment> Enrollments { get; }

        public EntityReaders(IRestClient rest)
        {
            Organizations = new EntityReader<OrganizationDto, Organization>(rest, OrganizationMapper.Map,
                new[] { "orgs", "schools" }, new[] { "org", "school" });
            Users = new EntityReader<UserDto, User>(rest, UserMapper.Map,
                new[] { "users", "students", "teachers" }, new[] { "user", "student", "teacher" });
            Classes = new EntityReader<ClassDto, RosterClass>(rest, ClassMapper.Map, new[] { "classes" }, new[] { "class" });
            AcademicSessions = new EntityReader<AcademicSessionDto, AcademicSession>(rest, AcademicSessionMapper.Map,
                new[] { "academicSessions" }, new[] { "academicSession" });
            Enrollments = new EntityReader<EnrollmentDto, Enrollment>(rest, EnrollmentMapper.Map,
                new[] { "enrollments" }, new[] { "enrollment" });
        }
    }
}
