using WebUntis.Platform.Domain.Entities.Users;
using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Data for creating or changing a user. Values that are null are not sent.</summary>
    public sealed record UserInput
    {
        /// <summary>Only for updates: unique id of the user. Must be empty for new users.</summary>
        public string? ExternUuid { get; init; }

        /// <summary>Login name. Unique.</summary>
        public required string Name { get; init; }

        /// <summary>Role.</summary>
        public required EUserRole Role { get; init; }

        /// <summary>Language, e.g. "de" or "deAT".</summary>
        public required string LanguageCode { get; init; }

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Shows whether the account is enabled.</summary>
        public bool? Enabled { get; init; }

        /// <summary>Person in the master data. Required for students, teachers, legal guardians and apprentice representatives.</summary>
        public UserReference? Person { get; init; }

        /// <summary>User group. Required for updates. New users receive the default group of their role if it is missing.</summary>
        public UserGroupInput? UserGroup { get; init; }

        /// <summary>Department.</summary>
        public UserReference? Department { get; init; }

        /// <summary>E-mail address.</summary>
        public string? Email { get; init; }

        /// <summary>Id in Office 365. Unique.</summary>
        public string? Office365Id { get; init; }

        /// <summary>
        /// Takes over all current values of a user. Use this for updates: Untis does not document whether missing values
        /// remain or are deleted.
        /// </summary>
        /// <param name="user">Current data from the server.</param>
        /// <returns>Input that changes nothing.</returns>
        public static UserInput FromExisting(User user) => new()
        {
            ExternUuid = user.ExternUuid,
            Name = user.Name,
            Role = user.Role,
            LanguageCode = user.LanguageCode ?? "",
            ExternKey = user.ExternKey,
            Enabled = user.Enabled,
            Person = user.Person == null ? null : new UserReference { Id = user.Person.Id },
            UserGroup = user.UserGroup == null ? null : new UserGroupInput { Id = user.UserGroup.Id },
            Department = user.Department == null ? null : new UserReference { Id = user.Department.Id },
            Email = user.Email,
            Office365Id = user.Office365Id
        };

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type and id.</returns>
        public override string ToString() => $"{nameof(UserInput)} {ExternUuid}";
    }
}
