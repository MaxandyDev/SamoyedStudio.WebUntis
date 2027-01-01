namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>School class that a student is assigned to. Requires a class and a start date.</summary>
    public sealed record StudentClassInput
    {
        /// <summary>Internal id of the class.</summary>
        public long? ClassId { get; init; }

        /// <summary>External id of the class.</summary>
        public string? ClassExternKey { get; init; }

        /// <summary>Short name of the class, e.g. "1A".</summary>
        public string? ClassName { get; init; }

        /// <summary>First day in the class.</summary>
        public DateOnly? StartDate { get; init; }
    }
}
