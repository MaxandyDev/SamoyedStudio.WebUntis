namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Status that a teacher is assigned to. One of the first three values is required.</summary>
    public sealed record TeacherStatusInput
    {
        /// <summary>Internal id of the status.</summary>
        public long? Id { get; init; }

        /// <summary>External id of the status.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name of the status.</summary>
        public string? ShortName { get; init; }

        /// <summary>First day, or null.</summary>
        public DateOnly? From { get; init; }

        /// <summary>Last day, or null.</summary>
        public DateOnly? To { get; init; }
    }
}
