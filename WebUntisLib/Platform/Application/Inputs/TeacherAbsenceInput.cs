using WebUntis.Platform.Domain.Entities.TeacherAbsences;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Data for creating or changing an absence of a teacher. Values that are null are not sent.</summary>
    public sealed record TeacherAbsenceInput
    {
        /// <summary>Start in the time zone of the school.</summary>
        public required DateTime Start { get; init; }

        /// <summary>End in the time zone of the school.</summary>
        public required DateTime End { get; init; }

        /// <summary>Internal id of the reason, or null.</summary>
        public long? ReasonId { get; init; }

        /// <summary>Note, at most 255 characters.</summary>
        public string? Note { get; init; }

        /// <summary>
        /// Takes over all current values of an absence. Use this for updates: Untis does not document whether missing values
        /// remain or are deleted.
        /// </summary>
        /// <param name="absence">Current data from the server.</param>
        /// <returns>Input that changes nothing.</returns>
        public static TeacherAbsenceInput FromExisting(TeacherAbsence absence) => new()
        {
            Start = absence.Start,
            End = absence.End,
            ReasonId = absence.ReasonId,
            Note = absence.Note
        };

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type.</returns>
        public override string ToString() => nameof(TeacherAbsenceInput);
    }
}
