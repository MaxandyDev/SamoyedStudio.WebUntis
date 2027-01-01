using System;
using WebUntis.JsonRpc.Application.Interfaces;
using WebUntis.JsonRpc.Domain.Entities;

namespace WebUntis.JsonRpc.Application.Session
{
    /// <summary>Default <see cref="ISession"/>: keeps the session in memory only.</summary>
    public class InMemorySession : ISession
    {
        /// <inheritdoc/>
        public bool IsAuthenticated { get; private set; }

        /// <inheritdoc/>
        public string SessionId { get; private set; }

        /// <inheritdoc/>
        public int PersonId { get; private set; }

        /// <inheritdoc/>
        public int PersonType { get; private set; }

        /// <inheritdoc/>
        public void Clear()
        {
            SessionId = null;
            PersonId = 0;
            PersonType = 0;
            IsAuthenticated = false;
        }

        /// <inheritdoc/>
        public void SetSession(SessionInfo sessionInfo)
        {
            if (sessionInfo == null) throw new ArgumentNullException(nameof(sessionInfo));

            SessionId = sessionInfo.SessionId;
            PersonId = sessionInfo.PersonId;
            PersonType = sessionInfo.PersonType;
            IsAuthenticated = true;
        }
    }
}
