using System.Net;

namespace WebUntis.Common.Domain.Exceptions
{
    /// <summary>
    /// The server answered with an HTTP error status. Derived classes contain more details if the server sent any.
    /// </summary>
    public class WebUntisHttpException : WebUntisException
    {
        /// <summary>HTTP status code.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>Reason phrase of the HTTP status.</summary>
        public string ReasonPhrase { get; }

        /// <summary>Unchanged content of the response.</summary>
        public string ResponseBody { get; }

        /// <summary>Creates the exception.</summary>
        public WebUntisHttpException(string method, HttpStatusCode statusCode, string reasonPhrase, string responseBody)
            : base(method, $"Server returned HTTP status {(int)statusCode} ({reasonPhrase}) for method '{method}'.")
        {
            StatusCode = statusCode;
            ReasonPhrase = reasonPhrase;
            ResponseBody = responseBody;
        }

        /// <summary>Creates the exception with a more precise message.</summary>
        /// <param name="method">Name of the API method.</param>
        /// <param name="statusCode">HTTP status code.</param>
        /// <param name="reasonPhrase">Reason phrase of the HTTP status.</param>
        /// <param name="responseBody">Unchanged content of the response.</param>
        /// <param name="message">Error message.</param>
        protected WebUntisHttpException(string method, HttpStatusCode statusCode, string reasonPhrase, string responseBody, string message)
            : base(method, message)
        {
            StatusCode = statusCode;
            ReasonPhrase = reasonPhrase;
            ResponseBody = responseBody;
        }
    }
}
