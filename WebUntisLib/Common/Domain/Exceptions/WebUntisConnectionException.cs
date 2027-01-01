using System;

namespace WebUntis.Common.Domain.Exceptions
{
    /// <summary>The server could not be reached. <see cref="System.Exception.InnerException"/> contains the cause.</summary>
    public sealed class WebUntisConnectionException : WebUntisException
    {
        /// <summary>Requested URL.</summary>
        public string Server { get; }

        /// <summary>Creates the exception.</summary>
        public WebUntisConnectionException(string server, Exception inner, string method)
            : base(method, $"Could not connect to '{server}' for method '{method}': {inner?.Message}", inner)
        {
            Server = server;
        }
    }
}
