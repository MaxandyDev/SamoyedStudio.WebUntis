using System.Net;
using WebUntis.Common.Domain.Enums;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.JsonRpc.Domain.Exceptions;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Errors
{
    /// <summary>Error cases that every API method has to handle in the same way.</summary>
    public class AllMethodsErrorTests
    {
        public static IEnumerable<object[]> AllCalls => ApiCalls.All;
        public static IEnumerable<object[]> CallsWithResult => ApiCalls.WithResult;

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task WithoutSession_ThrowsNotAuthenticated_AndSendsNothing(string call)
        {
            using var api = new TestApi();

            var ex = await Assert.ThrowsAsync<WebUntisNotAuthenticatedException>(() => ApiCalls.InvokeAsync(call, api.Client));

            Assert.False(string.IsNullOrEmpty(ex.Method));
            Assert.Empty(api.Server.Requests);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task ServerError_ThrowsServerException(string call)
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondError(-8509, "no right for method");

            var ex = await Assert.ThrowsAsync<WebUntisServerException>(() => ApiCalls.InvokeAsync(call, api.Client));

            Assert.Equal(-8509, ex.ErrorCode);
            Assert.Equal(api.Server.LastRequest.Method, ex.Method);
            Assert.Contains("no right for method", ex.Message);
        }

        [Theory]
        [MemberData(nameof(CallsWithResult))]
        public async Task MissingResult_ThrowsSerializationException(string call)
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondRaw("""{"jsonrpc":"2.0","id":"$ID"}""");

            var ex = await Assert.ThrowsAsync<WebUntisSerializationException>(() => ApiCalls.InvokeAsync(call, api.Client));

            Assert.Equal(api.Server.LastRequest.Method, ex.Method);
        }

        [Theory]
        [MemberData(nameof(CallsWithResult))]
        public async Task WrongResultType_ThrowsSerializationException(string call)
        {
            using var api = await TestApi.WithResultAsync("\"unerwartet\"");

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => ApiCalls.InvokeAsync(call, api.Client));
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task HttpError_ThrowsHttpException(string call)
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondRaw("<html>Fehler</html>", HttpStatusCode.InternalServerError);

            var ex = await Assert.ThrowsAsync<WebUntisHttpException>(() => ApiCalls.InvokeAsync(call, api.Client));

            Assert.Equal(HttpStatusCode.InternalServerError, ex.StatusCode);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task Cancellation_ThrowsOperationCanceled_EvenWithLogging(string call)
        {
            using var api = await TestApi.LoggedInAsync();
            api.Client.EnableLogging = true;
            api.Server.NeverAnswer = true;
            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(20));

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ApiCalls.InvokeAsync(call, api.Client, cts.Token));
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task LoggingEnabled_ServerError_IsLoggedAndReturnsDefault(string call)
        {
            using var api = await TestApi.LoggedInAsync();
            api.Client.EnableLogging = true;
            api.RespondError(-8509, "no right for method");

            object result = await ApiCalls.InvokeAsync(call, api.Client);

            Assert.Equal(ApiCalls.DefaultResult(call), result);
            var error = Assert.Single(api.Logger.Entries, e => e.Level == ELogLevel.Error);
            Assert.IsType<WebUntisServerException>(error.Exception);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task LoggingEnabled_WithoutSession_IsLoggedAndReturnsDefault(string call)
        {
            using var api = new TestApi();
            api.Client.EnableLogging = true;

            object result = await ApiCalls.InvokeAsync(call, api.Client);

            Assert.Equal(ApiCalls.DefaultResult(call), result);
            Assert.IsType<WebUntisNotAuthenticatedException>(Assert.Single(api.Logger.Entries).Exception);
        }

        [Theory]
        [MemberData(nameof(CallsWithResult))]
        public async Task LoggingEnabled_MissingResult_IsLoggedAndReturnsDefault(string call)
        {
            using var api = await TestApi.LoggedInAsync();
            api.Client.EnableLogging = true;
            api.RespondRaw("{}");

            Assert.Equal(ApiCalls.DefaultResult(call), await ApiCalls.InvokeAsync(call, api.Client));
            Assert.Single(api.Logger.Entries, e => e.Level == ELogLevel.Error);
        }
    }
}
