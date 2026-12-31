using WebUntis.Application.Client;
using WebUntis.Application.Commands;
using WebUntis.Application.Interfaces;
using WebUntis.Application.Session;
using WebUntis.Domain.Entities;
using WebUntis.Domain.Enums;
using WebUntis.Domain.Exceptions;
using WebUntis.Infrastructure.Protocol;
using WebUntis.Tests.Support;

namespace WebUntis.Tests.Client
{
    public class ErrorModeTests
    {
        [Fact]
        public async Task LoggingDisabled_LogsNothing()
        {
            using var api = await TestApi.WithResultAsync("[]");
            await api.Client.GetTeachersAsync();

            api.RespondError(-1, "x");
            await Assert.ThrowsAsync<WebUntisServerException>(() => api.Client.GetTeachersAsync());

            Assert.Empty(api.Logger.Entries);
        }

        [Fact]
        public async Task LoggingEnabled_LogsSuccessfulCallsAsInfo()
        {
            using var api = await TestApi.WithResultAsync("[]");
            api.Client.EnableLogging = true;

            await api.Client.GetTeachersAsync();

            Assert.Equal(ELogLevel.Info, Assert.Single(api.Logger.Entries).Level);
        }

        [Fact]
        public async Task LoggingEnabled_UnexpectedTransportError_DoesNotThrow()
        {
            var logger = new RecordingLogger();
            var session = new InMemorySession();
            session.SetSession(new SessionInfo("abc", 1, 2));
            using var client = new WebUntisClient("a", "b", new BrokenTransport(), session, logger) { EnableLogging = true };

            Assert.Null(await client.GetTeachersAsync());

            Assert.IsType<InvalidOperationException>(Assert.Single(logger.Entries, e => e.Level == ELogLevel.Error).Exception);
        }

        [Fact]
        public async Task CustomTransportReturningNull_ThrowsSerializationException()
        {
            var session = new InMemorySession();
            session.SetSession(new SessionInfo("abc", 1, 2));
            using var client = new WebUntisClient("a", "b", new NullTransport(), session, new RecordingLogger());

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => client.GetTeachersAsync());
        }

        [Fact]
        public async Task ThrownException_KeepsOriginalStackTrace()
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondError(-1, "x");

            var ex = await Assert.ThrowsAsync<WebUntisServerException>(() => api.Client.GetTeachersAsync());

            Assert.Contains("HttpWebUntisTransport", ex.StackTrace);
        }

        [Fact]
        public async Task InvalidTimetableOptions_ThrowArgumentException()
        {
            using var api = await TestApi.LoggedInAsync();

            await Assert.ThrowsAsync<ArgumentNullException>(() => api.Client.GetTimetableCustomizableAsync(null));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Client.GetTimetableCustomizableAsync(
                new GetTimetableCustomizableCommand.TimetableCustomizableOptions()));

            Assert.Equal("authenticate", api.Server.LastRequest.Method);
        }

        [Theory]
        [InlineData(EElementType.Teacher)]
        [InlineData(EElementType.Subject)]
        [InlineData(EElementType.Room)]
        public async Task ClassregEvents_UnsupportedElementType_Throws(EElementType type)
        {
            using var api = await TestApi.LoggedInAsync();

            await Assert.ThrowsAsync<ArgumentException>(
                () => api.Client.GetClassregEventsForElementAsync(20250101, 20250131, 1, type));
        }

        [Fact]
        public async Task ClassregEvents_MissingElementId_Throws()
        {
            using var api = await TestApi.LoggedInAsync();

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => api.Client.GetClassregEventsForElementAsync(20250101, 20250131, null, EElementType.Klasse));
        }

        [Fact]
        public async Task LoggingEnabled_InvalidArguments_DoNotThrow()
        {
            using var api = await TestApi.LoggedInAsync();
            api.Client.EnableLogging = true;

            Assert.Null(await api.Client.GetTimetableCustomizableAsync(null));

            Assert.IsType<ArgumentNullException>(Assert.Single(api.Logger.Entries).Exception);
        }

        private sealed class BrokenTransport : IWebUntisTransport
        {
            public Task<TResult> SendAsync<TParams, TResult>(string server, WebUntisRequest<TParams> request,
                string sessionId, CancellationToken ct) => throw new InvalidOperationException("kaputt");
        }

        private sealed class NullTransport : IWebUntisTransport
        {
            public Task<TResult> SendAsync<TParams, TResult>(string server, WebUntisRequest<TParams> request,
                string sessionId, CancellationToken ct) => Task.FromResult(default(TResult));
        }
    }
}
