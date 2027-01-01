namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Link from a user to a user group. One of the values is sufficient.</summary>
    public sealed record UserGroupInput
    {
        /// <summary>Internal WebUntis id.</summary>
        public long? Id { get; init; }

        /// <summary>Name of the user group.</summary>
        public string? Name { get; init; }
    }
}
