using System.Net;

namespace WebUntis.Domain.Exceptions
{
    /// <summary>
    /// The server answered with an HTTP error status and without a JSON-RPC error object.
    /// </summary>
    public sealed class WebUntisHttpException : WebUntisException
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
    }
}
