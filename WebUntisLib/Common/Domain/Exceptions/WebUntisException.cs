using System;

namespace WebUntis.Common.Domain.Exceptions
{
    /// <summary>Base class of all errors reported by this library.</summary>
    public abstract class WebUntisException : Exception
    {
        /// <summary>Name of the API method that failed, e.g. "getTeachers".</summary>
        public string Method { get; }

        /// <summary>Initializes the base class.</summary>
        /// <param name="method">Name of the API method.</param>
        /// <param name="message">Error message.</param>
        /// <param name="inner">Cause, or null.</param>
        protected WebUntisException(string method, string message, Exception inner = null)
            : base(message, inner)
        {
            Method = method;
        }
    }
}
