namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Session returned by a successful login.</summary>
    public sealed class SessionInfo
    {
        /// <summary>Session id that authenticates all further requests.</summary>
        public string SessionId { get; }

        /// <summary>Internal id of the person who logged in.</summary>
        public int PersonId { get; }

        /// <summary>Type of the person: 2 = teacher, 5 = student (see <see cref="Enums.EPersonType"/>).</summary>
        public int PersonType { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public SessionInfo(string sessionId, int personId, int personType)
        {
            SessionId = sessionId;
            PersonId = personId;
            PersonType = personType;
        }
    }
}
