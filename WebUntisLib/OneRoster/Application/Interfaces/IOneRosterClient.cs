using WebUntis.Common.Application.Interfaces;
using WebUntis.OneRoster.Application.Interfaces;
using WebUntis.OneRoster.Domain.Entities;

namespace WebUntis.OneRoster
{
    /// <summary>
    /// Read access to the OneRoster 1.1 API of WebUntis. Use this interface for dependency injection and tests.
    /// </summary>
    public interface IOneRosterClient : IWebUntisClient
    {
        /// <summary>Organizations. WebUntis returns the same data as for <see cref="Schools"/>.</summary>
        IOneRosterCollection<Organization> Organizations { get; }

        /// <summary>Schools.</summary>
        IOneRosterCollection<Organization> Schools { get; }

        /// <summary>Users of all roles.</summary>
        IOneRosterCollection<User> Users { get; }

        /// <summary>Students with a user account.</summary>
        IOneRosterPeople Students { get; }

        /// <summary>Teachers with a user account.</summary>
        IOneRosterPeople Teachers { get; }

        /// <summary>Lessons. OneRoster calls them classes, see <see cref="RosterClass"/>.</summary>
        IOneRosterCollection<RosterClass> Classes { get; }

        /// <summary>School years.</summary>
        IOneRosterCollection<AcademicSession> AcademicSessions { get; }

        /// <summary>Participation of students and teachers in lessons.</summary>
        IOneRosterEnrollments Enrollments { get; }
    }
}
