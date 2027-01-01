using WebUntis.Common.Domain.Exceptions;

namespace WebUntis.JsonRpc.Domain.Exceptions
{
    /// <summary>The server answered with a JSON-RPC error, e.g. wrong credentials or missing rights.</summary>
    public sealed class WebUntisServerException : WebUntisException
    {
        /// <summary>Error code of the server, e.g. -8504 (bad credentials) or -8509 (no right for the method).</summary>
        public int ErrorCode { get; }

        /// <summary>Additional error data, or null.</summary>
        public object ErrorData { get; }

        /// <summary>Creates the exception.</summary>
        public WebUntisServerException(string method, int errorCode, string errorMessage, object errorData)
            : base(method, $"Server returned error {errorCode} for method '{method}': {errorMessage}")
        {
            ErrorCode = errorCode;
            ErrorData = errorData;
        }
    }
}
