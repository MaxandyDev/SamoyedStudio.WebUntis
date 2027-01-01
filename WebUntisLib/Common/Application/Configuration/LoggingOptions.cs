using WebUntis.Common.Domain.Enums;

namespace WebUntis.Common.Application.Configuration
{
    /// <summary>Settings for the log file.</summary>
    public sealed class LoggingOptions
    {
        /// <summary>Path of the log file. A missing directory is created.</summary>
        public string FilePath { get; set; } = "webuntis_log.log";

        /// <summary>Entries below this level are not written. Default: <see cref="ELogLevel.Warning"/>.</summary>
        public ELogLevel MinimumLevel { get; set; } = ELogLevel.Warning;

        /// <summary>
        /// When the file would exceed this size, it is renamed to "&lt;FilePath&gt;.old" (replacing an older one)
        /// and a new file is started. 0 or less means no limit.
        /// </summary>
        public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024; // 10MB

        /// <summary>false: an existing file is overwritten with the first entry of this logger.</summary>
        public bool AppendToExistingFile { get; set; } = true;
    }
}
