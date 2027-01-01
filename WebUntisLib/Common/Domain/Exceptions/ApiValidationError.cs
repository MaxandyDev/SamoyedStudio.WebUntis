namespace WebUntis.Common.Domain.Exceptions
{
    /// <summary>Single problem that the server found in a request.</summary>
    public sealed class ApiValidationError
    {
        /// <summary>Location of the invalid value, e.g. "students[0].externKey".</summary>
        public string Path { get; }

        /// <summary>Description of the problem.</summary>
        public string Message { get; }

        /// <summary>Violated rule, e.g. "field.mustNotBeBlank", or null.</summary>
        public string? Key { get; }

        /// <summary>Limit that was violated, e.g. a maximum length, or null.</summary>
        public string? Constraint { get; }

        /// <summary>Position of the affected element in a list, starting at 0, or null.</summary>
        public int? Index { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        /// <param name="path">Location of the invalid value.</param>
        /// <param name="message">Description of the problem.</param>
        /// <param name="key">Violated rule.</param>
        /// <param name="constraint">Limit that was violated.</param>
        /// <param name="index">Position of the affected element.</param>
        public ApiValidationError(string path, string message, string? key = null, string? constraint = null, int? index = null)
        {
            Path = path;
            Message = message;
            Key = key;
            Constraint = constraint;
            Index = index;
        }
    }
}
