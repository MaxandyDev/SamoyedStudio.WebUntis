namespace WebUntis.Common.Domain.Enums
{
    /// <summary>Severity of a log entry.</summary>
    public enum ELogLevel
    {
        /// <summary>Diagnostic details.</summary>
        Debug = 0,

        /// <summary>Every API call.</summary>
        Info = 1,

        /// <summary>Unexpected but tolerable conditions (default minimum level).</summary>
        Warning = 2,

        /// <summary>Failed API calls.</summary>
        Error = 3
    }
}
