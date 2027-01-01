using WebUntis.Common.Domain.Exceptions;

namespace WebUntis.JsonRpc.Domain.Exceptions
{
    /// <summary>A method was called without an active session. Call StartSessionAsync first.</summary>
    public sealed class WebUntisNotAuthenticatedException : WebUntisException
    {
        /// <summary>Creates the exception.</summary>
        public WebUntisNotAuthenticatedException(string method)
            : base(method, $"Method '{method}' requires an active session. Call StartSessionAsync first.")
        {
        }
    }
}
