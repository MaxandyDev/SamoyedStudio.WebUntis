using System.Net;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.Tests.Common.Support;

namespace WebUntis.Tests.Common.Rest
{
    public class ApiErrorTests
    {
        private static async Task<WebUntisHttpException> SendAsync(string body, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            using var api = new ApiFixture();
            api.Server.Respond(body, status);
            return await Assert.ThrowsAnyAsync<WebUntisHttpException>(() => api.Rest.SendAsync(ApiRequest.Get("x"), default));
        }

        [Fact]
        public async Task PlatformError()
        {
            var ex = Assert.IsType<WebUntisApiException>(await SendAsync(
                """{"errorCode":"FORBIDDEN","errorMessage":"Access denied.","requestId":"r1","traceId":"t1"}""", HttpStatusCode.Forbidden));

            Assert.Equal(HttpStatusCode.Forbidden, ex.StatusCode);
            Assert.Equal("FORBIDDEN", ex.ErrorCode);
            Assert.Equal("r1", ex.RequestId);
            Assert.Equal("t1", ex.TraceId);
            Assert.Empty(ex.ValidationErrors);
            Assert.Contains("Access denied.", ex.Message);
        }

        [Fact]
        public async Task PlatformValidationError()
        {
            var ex = Assert.IsType<WebUntisApiException>(await SendAsync("""
                {"errorCode":"VALIDATION_ERROR","requestId":"r1","traceId":"t1","validationErrors":[
                 {"path":"students[1].externKey","errorMessage":"must not be blank","errorKey":"field.mustNotBeBlank","index":1,"constraintValue":"5"},
                 {"path":"a","errorMessage":"b"}]}
                """));

            Assert.Equal(2, ex.ValidationErrors.Count);
            ApiValidationError first = ex.ValidationErrors[0];
            Assert.Equal("students[1].externKey", first.Path);
            Assert.Equal("must not be blank", first.Message);
            Assert.Equal("field.mustNotBeBlank", first.Key);
            Assert.Equal("5", first.Constraint);
            Assert.Equal(1, first.Index);
            Assert.Null(ex.ValidationErrors[1].Key);
            Assert.Null(ex.ValidationErrors[1].Index);
            Assert.Contains("students[1].externKey: must not be blank", ex.Message);
        }

        [Theory]
        [InlineData("""{"title":"Bad Request","status":400,"detail":"At least one filter is required."}""", "At least one filter is required.")]
        [InlineData("""{"title":"Bad Request","status":400}""", "Bad Request")]
        [InlineData("""{"error":{"message":"Validation Failed","details":["a","b"]}}""", "Validation Failed: a; b")]
        [InlineData("""{"error":{"message":"Validation Failed"}}""", "Validation Failed")]
        public async Task OtherPlatformFormats(string body, string message)
        {
            var ex = Assert.IsType<WebUntisApiException>(await SendAsync(body));

            Assert.EndsWith(": " + message, ex.Message);
            Assert.Null(ex.ErrorCode);
        }

        [Fact]
        public async Task NotificationWithoutValidRecipient()
        {
            var ex = Assert.IsType<WebUntisApiException>(await SendAsync("""
                {"externalId":"n1","status":"NO_VALID_RECIPIENT_USER_FOUND","recipientFailures":[
                 {"userUuid":"secret-id","reason":"NOT_ACTIVE"},{"userUuid":"b","reason":"NOT_ACTIVE"},{"userUuid":"c","reason":"NOT_FOUND"},1]}
                """, HttpStatusCode.UnprocessableEntity));

            Assert.Equal("NO_VALID_RECIPIENT_USER_FOUND", ex.ErrorCode);
            Assert.Contains("2 x NOT_ACTIVE, 1 x NOT_FOUND", ex.Message);
            Assert.DoesNotContain("secret-id", ex.Message);
            Assert.IsType<WebUntisApiException>(await SendAsync("""{"recipientFailures":null}"""));
        }

        [Theory]
        [InlineData("\"invalid data\"")]
        [InlineData("[\"invalid data\"]")]
        public async Task OneRosterError(string codeMinor)
        {
            var ex = Assert.IsType<WebUntisApiException>(await SendAsync(
                "[{\"errorCode\":4001,\"codeMajor\":\"failure\",\"severity\":\"error\",\"codeMinor\":" + codeMinor + ",\"description\":\"Invalid filter.\"}]"));

            Assert.Equal("invalid data", ex.ErrorCode);
            Assert.Contains("Invalid filter.", ex.Message);
        }

        [Theory]
        [InlineData("")]
        [InlineData("<html>")]
        [InlineData("{}")]
        [InlineData("[]")]
        [InlineData("[1]")]
        [InlineData("5")]
        [InlineData("""{"error":"text"}""")]
        public async Task UnknownFormat_ThrowsHttpException(string body)
        {
            var ex = Assert.IsType<WebUntisHttpException>(await SendAsync(body, HttpStatusCode.BadGateway));

            Assert.Equal(HttpStatusCode.BadGateway, ex.StatusCode);
            Assert.Equal(body, ex.ResponseBody);
        }

        [Fact]
        public async Task IncompleteFormats_DoNotFail()
        {
            Assert.IsType<WebUntisApiException>(await SendAsync("""{"errorCode":null,"validationErrors":[1,{}]}"""));
            Assert.IsType<WebUntisApiException>(await SendAsync("""[{}]"""));
        }
    }
}
