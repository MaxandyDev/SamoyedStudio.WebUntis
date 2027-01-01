using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Domain.Enums;

namespace WebUntis.Common.Infrastructure.Logging
{
    /// <summary>Default <see cref="ILogger"/>: writes to a text file.</summary>
    public sealed class Logger : ILogger
    {
        private readonly object _lock = new object();
        private LoggingOptions _options = new LoggingOptions();
        private string _startedFilePath;

        /// <inheritdoc/>
        public void Configure(LoggingOptions options)
            => _options = options ?? throw new ArgumentNullException(nameof(options));

        /// <inheritdoc/>
        public void Log(ELogLevel level, string message, Exception exception = null)
        {
            if (level < _options.MinimumLevel)
                return;

            var line = $"{DateTime.UtcNow:O} [{level}] {message}" + (exception != null ? $"{Environment.NewLine}{exception}" : string.Empty);
            lock (_lock)
            {
                try
                {
                    Write(line + Environment.NewLine);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                                           || ex is ArgumentException || ex is NotSupportedException)
                {
                    // A log file that cannot be written must not break the API call.
                    Trace.TraceWarning($"WebUntis log file could not be written: {ex.Message}");
                }
            }
        }

        private void Write(string text)
        {
            string path = Path.GetFullPath(_options.FilePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");

            bool firstEntry = path != _startedFilePath;
            if (firstEntry && !_options.AppendToExistingFile)
            {
                File.WriteAllText(path, text);
            }
            else
            {
                RotateIfNecessary(path, Encoding.UTF8.GetByteCount(text));
                File.AppendAllText(path, text);
            }

            _startedFilePath = path;
        }

        private void RotateIfNecessary(string path, int additionalBytes)
        {
            var file = new FileInfo(path);
            if (_options.MaxFileSizeBytes <= 0 || !file.Exists || file.Length == 0)
                return;

            if (file.Length + additionalBytes > _options.MaxFileSizeBytes)
                File.Move(path, path + ".old", overwrite: true);
        }
    }
}
