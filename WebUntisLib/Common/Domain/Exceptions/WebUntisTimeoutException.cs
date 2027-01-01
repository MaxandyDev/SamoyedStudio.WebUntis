using System;

namespace WebUntis.Common.Domain.Exceptions
{
    /// <summary>The server did not answer in time.</summary>
    public sealed class WebUntisTimeoutException : WebUntisException
    {
        /// <summary>Time limit that was exceeded.</summary>
        public TimeSpan Timeout { get; }

        /// <summary>Creates the exception.</summary>
        public WebUntisTimeoutException(string method, TimeSpan timeout)
            : base(method, $"The request for method '{method}' timed out after {timeout.TotalSeconds:F1}s.")
        {
            Timeout = timeout;
        }
    }
}
