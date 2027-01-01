namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Student that a legal guardian is responsible for. One of the values is sufficient.</summary>
    public sealed record GuardianStudentInput
    {
        /// <summary>Internal id of the student.</summary>
        public long? Id { get; init; }

        /// <summary>External id of the student.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name of the student.</summary>
        public string? ShortName { get; init; }

        /// <summary>National id of the student.</summary>
        public string? NationalId { get; init; }
    }
}
