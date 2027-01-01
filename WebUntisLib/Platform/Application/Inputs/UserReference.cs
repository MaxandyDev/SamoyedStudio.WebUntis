namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Link from a user to a person or a department. One of the values is sufficient.</summary>
    public sealed record UserReference
    {
        /// <summary>Internal WebUntis id.</summary>
        public long? Id { get; init; }

        /// <summary>External id.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name.</summary>
        public string? Shortname { get; init; }
    }
}
