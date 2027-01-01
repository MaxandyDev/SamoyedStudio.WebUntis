namespace WebUntis.Platform.Domain.Entities.Rooms
{
    /// <summary>Person in charge of a room.</summary>
    public sealed class RoomManager
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Unique id of the user.</summary>
        public string? Uuid { get; init; }

        /// <summary>Login name.</summary>
        public string? Username { get; init; }

        /// <summary>Full name.</summary>
        public string? FullName { get; init; }
    }
}
