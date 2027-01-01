using WebUntis.JsonRpc.Domain.Entities;

namespace WebUntis.JsonRpc.Application.Interfaces
{
    /// <summary>Stores the session between API calls.</summary>
    public interface ISession
    {
        /// <summary>true while a session is active.</summary>
        bool IsAuthenticated { get; }

        /// <summary>Current session id, or null without a session.</summary>
        string SessionId { get; }

        /// <summary>Id of the person who logged in, or 0 without a session.</summary>
        int PersonId { get; }

        /// <summary>Type of the person who logged in (2 = teacher, 5 = student), or 0 without a session.</summary>
        int PersonType { get; }

        /// <summary>Stores the session after a successful login.</summary>
        /// <param name="sessionInfo">New session.</param>
        void SetSession(SessionInfo sessionInfo);
        /// <summary>Discards the session.</summary>
        void Clear();
    }
}
