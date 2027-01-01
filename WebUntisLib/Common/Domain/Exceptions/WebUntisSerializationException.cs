using System;

namespace WebUntis.Common.Domain.Exceptions
{
    /// <summary>The response could not be read: invalid JSON, a missing result or invalid values.</summary>
    public sealed class WebUntisSerializationException : WebUntisException
    {
        /// <summary>Creates the exception.</summary>
        public WebUntisSerializationException(string method, Exception inner)
            : base(method, $"Failed to deserialize the response for method '{method}': {inner?.Message}", inner)
        {
        }
    }
}
