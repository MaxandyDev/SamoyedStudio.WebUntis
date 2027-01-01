using WebUntis.OneRoster.Domain.Enums;

namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>User of WebUntis, e.g. a student or a teacher. People without a user account are not available in OneRoster.</summary>
    public sealed class User : OneRosterEntity
    {
        /// <summary>Login name.</summary>
        public string? Username { get; init; }

        /// <summary>
        /// Shows whether the user account is active, or null if the server does not tell. This is independent of
        /// <see cref="OneRosterEntity.Status"/>, which describes the person.
        /// </summary>
        public bool? IsEnabled { get; init; }

        /// <summary>First name.</summary>
        public string? GivenName { get; init; }

        /// <summary>Middle name.</summary>
        public string? MiddleName { get; init; }

        /// <summary>Last name.</summary>
        public string? FamilyName { get; init; }

        /// <summary>Role of the user.</summary>
        public EUserRole Role { get; init; }

        /// <summary>Identifier of the person, or null.</summary>
        public string? Identifier { get; init; }

        /// <summary>E-mail address, or null.</summary>
        public string? Email { get; init; }

        /// <summary>Mobile number, or null.</summary>
        public string? Sms { get; init; }

        /// <summary>Phone number, or null.</summary>
        public string? Phone { get; init; }

        /// <summary>Additional ids of the user, e.g. to find the person in the Platform API.</summary>
        public IReadOnlyList<UserIdentifier> UserIds { get; init; } = Array.Empty<UserIdentifier>();

        /// <summary>Schools of the user.</summary>
        public IReadOnlyList<EntityReference> Organizations { get; init; } = Array.Empty<EntityReference>();

        /// <summary>Related users, e.g. the parents of a student.</summary>
        public IReadOnlyList<EntityReference> Agents { get; init; } = Array.Empty<EntityReference>();

        /// <summary>Grades of the user.</summary>
        public IReadOnlyList<string> Grades { get; init; } = Array.Empty<string>();

        /// <summary>Returns an additional id of the user.</summary>
        /// <param name="type">Kind of the id, see <see cref="UserIdentifierTypes"/>.</param>
        /// <returns>The id, or null if the user does not have one of this kind.</returns>
        public string? GetUserId(string type)
        {
            // Untis documents both "national-id" and "national_id".
            string Normalize(string value) => value.Replace('_', '-');
            return UserIds.FirstOrDefault(i => string.Equals(Normalize(i.Type), Normalize(type), StringComparison.OrdinalIgnoreCase))?.Identifier;
        }
    }
}
