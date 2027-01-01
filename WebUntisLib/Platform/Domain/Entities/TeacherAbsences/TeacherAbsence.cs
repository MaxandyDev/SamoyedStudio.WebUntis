namespace WebUntis.Platform.Domain.Entities.TeacherAbsences
{
    /// <summary>Absence of a teacher.</summary>
    public sealed class TeacherAbsence
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Time of the last change.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>Start in the time zone of the school.</summary>
        public DateTime Start { get; init; }

        /// <summary>End in the time zone of the school.</summary>
        public DateTime End { get; init; }

        /// <summary>Internal id of the teacher.</summary>
        public long TeacherId { get; init; }

        /// <summary>Internal id of the reason, or null.</summary>
        public long? ReasonId { get; init; }

        /// <summary>Shows whether the absence was deleted.</summary>
        public bool Deleted { get; init; }

        /// <summary>Note, or null.</summary>
        public string? Note { get; init; }
    }
}
