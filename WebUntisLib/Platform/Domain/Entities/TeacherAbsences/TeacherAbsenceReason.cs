namespace WebUntis.Platform.Domain.Entities.TeacherAbsences
{
    /// <summary>Reason for the absence of a teacher.</summary>
    public sealed class TeacherAbsenceReason
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Shows whether the reason was deleted.</summary>
        public bool IsDeleted { get; init; }

        /// <summary>Short name.</summary>
        public string Name { get; init; } = "";

        /// <summary>Long name.</summary>
        public string? LongName { get; init; }

        /// <summary>Shows whether the absence counts in the substitution statistics.</summary>
        public bool CountAbsence { get; init; }

        /// <summary>Shows whether this is maternity leave.</summary>
        public bool IsMaternityLeave { get; init; }

        /// <summary>Shows whether this is parental leave.</summary>
        public bool IsParentalLeave { get; init; }
    }
}
