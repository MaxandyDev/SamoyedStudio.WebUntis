using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Domain.Enums;
using WebUntis.Common.Infrastructure.Logging;

namespace WebUntis.Tests.Common
{
    public sealed class LoggerTests : IDisposable
    {
        private readonly string _directory = Path.Combine(Path.GetTempPath(), "webuntis-tests-" + Guid.NewGuid().ToString("N"));
        private readonly Logger _logger = new();

        private string LogFile => Path.Combine(_directory, "logs", "test.log");

        private void Configure(Action<LoggingOptions> change = null)
        {
            var options = new LoggingOptions { FilePath = LogFile, MinimumLevel = ELogLevel.Debug };
            change?.Invoke(options);
            _logger.Configure(options);
        }

        public void Dispose()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, recursive: true);
        }

        [Fact]
        public void WritesLevelMessageAndException_AndCreatesDirectory()
        {
            Configure();

            _logger.Log(ELogLevel.Error, "Nachricht", new InvalidOperationException("Ursache"));

            string text = File.ReadAllText(LogFile);
            Assert.Contains("[Error] Nachricht", text);
            Assert.Contains("Ursache", text);
        }

        [Theory]
        [InlineData(ELogLevel.Info, false)]
        [InlineData(ELogLevel.Warning, true)]
        [InlineData(ELogLevel.Error, true)]
        public void MinimumLevel_IsRespected(ELogLevel level, bool written)
        {
            Configure(o => o.MinimumLevel = ELogLevel.Warning);

            _logger.Log(level, "Nachricht");

            Assert.Equal(written, File.Exists(LogFile));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void AppendToExistingFile_IsRespected(bool append)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogFile));
            File.WriteAllText(LogFile, "alt" + Environment.NewLine);
            Configure(o => o.AppendToExistingFile = append);

            _logger.Log(ELogLevel.Info, "eins");
            _logger.Log(ELogLevel.Info, "zwei");

            string text = File.ReadAllText(LogFile);
            Assert.Equal(append, text.StartsWith("alt"));
            Assert.Contains("eins", text);
            Assert.Contains("zwei", text);
        }

        [Fact]
        public void MaxFileSize_StartsNewFile()
        {
            Configure(o => o.MaxFileSizeBytes = 200);

            for (int i = 0; i < 20; i++)
                _logger.Log(ELogLevel.Info, "Eintrag " + i);

            Assert.True(new FileInfo(LogFile).Length <= 200);
            Assert.True(File.Exists(LogFile + ".old"));
            Assert.Contains("Eintrag 19", File.ReadAllText(LogFile));
        }

        [Fact]
        public void MaxFileSizeZero_MeansUnlimited()
        {
            Configure(o => o.MaxFileSizeBytes = 0);

            for (int i = 0; i < 20; i++)
                _logger.Log(ELogLevel.Info, "Eintrag " + i);

            Assert.Equal(20, File.ReadAllLines(LogFile).Length);
        }

        [Fact]
        public void UnwritableFile_DoesNotThrow()
        {
            Directory.CreateDirectory(LogFile); // the path is a directory
            Configure();
            _logger.Log(ELogLevel.Error, "Nachricht");

            Configure(o => o.FilePath = null);
            _logger.Log(ELogLevel.Error, "Nachricht");

            Configure(o => o.FilePath = "");
            _logger.Log(ELogLevel.Error, "Nachricht");
        }

        [Fact]
        public void NullOptions_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => _logger.Configure(null));
        }
    }
}
