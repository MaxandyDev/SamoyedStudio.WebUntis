namespace WebUntis.Platform.Domain.Entities.Users
{
    /// <summary>User group.</summary>
    public sealed class UserGroup
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>Name.</summary>
        public string? Name { get; init; }
    }
}
