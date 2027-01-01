using System.Net;

namespace WebUntis.Common.Domain.Exceptions
{
    /// <summary>The OneRoster or Platform API rejected a request and described the reason.</summary>
    public sealed class WebUntisApiException : WebUntisHttpException
    {
        /// <summary>Code for handling the error in a program, e.g. "VALIDATION_ERROR" or "FORBIDDEN", or null.</summary>
        public string? ErrorCode { get; }

        /// <summary>Id of the request. Untis support asks for it. Null if the server does not send one.</summary>
        public string? RequestId { get; }

        /// <summary>Id for tracing the request on the server, or null.</summary>
        public string? TraceId { get; }

        /// <summary>All problems found in the request. Empty if the server does not list any.</summary>
        public IReadOnlyList<ApiValidationError> ValidationErrors { get; }

        /// <summary>Creates the exception.</summary>
        /// <param name="method">Name of the API method.</param>
        /// <param name="statusCode">HTTP status code.</param>
        /// <param name="reasonPhrase">Reason phrase of the HTTP status.</param>
        /// <param name="responseBody">Unchanged content of the response.</param>
        /// <param name="errorMessage">Description sent by the server.</param>
        /// <param name="errorCode">Error code sent by the server.</param>
        /// <param name="requestId">Id of the request.</param>
        /// <param name="traceId">Id for tracing the request.</param>
        /// <param name="validationErrors">Problems found in the request.</param>
        public WebUntisApiException(string method, HttpStatusCode statusCode, string reasonPhrase, string responseBody,
            string errorMessage, string? errorCode = null, string? requestId = null, string? traceId = null,
            IReadOnlyList<ApiValidationError>? validationErrors = null)
            : base(method, statusCode, reasonPhrase, responseBody,
                $"Server rejected '{method}' with HTTP status {(int)statusCode}"
                + (errorCode == null ? "" : $" ({errorCode})") + $": {errorMessage}")
        {
            ErrorCode = errorCode;
            RequestId = requestId;
            TraceId = traceId;
            ValidationErrors = validationErrors ?? Array.Empty<ApiValidationError>();
        }
    }
}
