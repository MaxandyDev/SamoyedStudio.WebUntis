using System.Net;

namespace WebUntis.Common.Domain.Exceptions
{
    /// <summary>
    /// The server did not issue an access token, usually because the tenant id, client id or password is wrong
    /// or belongs to the other environment.
    /// </summary>
    public sealed class WebUntisAuthenticationException : WebUntisHttpException
    {
        /// <summary>Creates the exception.</summary>
        /// <param name="method">Name of the API method.</param>
        /// <param name="statusCode">HTTP status code.</param>
        /// <param name="reasonPhrase">Reason phrase of the HTTP status.</param>
        /// <param name="responseBody">Unchanged content of the response.</param>
        public WebUntisAuthenticationException(string method, HttpStatusCode statusCode, string reasonPhrase, string responseBody)
            : base(method, statusCode, reasonPhrase, responseBody,
                $"No access token received for method '{method}': HTTP status {(int)statusCode} ({reasonPhrase}). Check tenant id, client id, password and environment.")
        {
        }
    }
}
