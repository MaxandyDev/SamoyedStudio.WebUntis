using WebUntis.Platform.Domain.Entities.Common;
using WebUntis.Platform.Domain.Entities.LegalGuardians;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Data for creating or changing a legal guardian. Values that are null are not sent.</summary>
    public sealed record LegalGuardianInput
    {
        /// <summary>Only for updates: internal id. Must be empty for new entries.</summary>
        public long? Id { get; init; }

        /// <summary>Last name.</summary>
        public required string LastName { get; init; }

        /// <summary>Students that the person is responsible for.</summary>
        public required IReadOnlyList<GuardianStudentInput> Students { get; init; }

        /// <summary>Unique short name.</summary>
        public string? ShortName { get; init; }

        /// <summary>External id. Unique.</summary>
        public string? ExternKey { get; init; }

        /// <summary>National id. Unique.</summary>
        public string? NationalId { get; init; }

        /// <summary>First name.</summary>
        public string? Forename { get; init; }

        /// <summary>Degree.</summary>
        public string? Degree { get; init; }

        /// <summary>Grade.</summary>
        public string? Grade { get; init; }

        /// <summary>Postgrade.</summary>
        public string? Postgrade { get; init; }

        /// <summary>Address, or null.</summary>
        public PersonAddress? Address { get; init; }

        /// <summary>User account, or null.</summary>
        public PersonAccount? User { get; init; }

        /// <summary>
        /// Takes over all current values of a legal guardian. Use this for updates: Untis does not document whether missing values
        /// remain or are deleted.
        /// </summary>
        /// <param name="guardian">Current data from the server.</param>
        /// <returns>Input that changes nothing.</returns>
        public static LegalGuardianInput FromExisting(LegalGuardian guardian) => new()
        {
            Id = guardian.Id,
            LastName = guardian.LastName ?? "",
            ShortName = guardian.ShortName,
            ExternKey = guardian.ExternKey,
            NationalId = guardian.NationalId,
            Forename = guardian.Forename,
            Degree = guardian.Degree,
            Grade = guardian.Grade,
            Postgrade = guardian.Postgrade,
            Students = guardian.Students.Select(s => new GuardianStudentInput { Id = s.Id }).ToArray(),
            Address = guardian.Address,
            User = guardian.User == null ? null : guardian.User with { DateLastModified = null }
        };

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type and id.</returns>
        public override string ToString() => $"{nameof(LegalGuardianInput)} {Id}";
    }
}
