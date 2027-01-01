using System.Net;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.JsonRpc.Domain.Exceptions;

namespace WebUntis.Tests.JsonRpc.Errors
{
    public class ExceptionTests
    {
        private static readonly Exception Inner = new InvalidOperationException("Ursache");

        public static IEnumerable<object[]> AllExceptionTypes => typeof(WebUntisException).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(WebUntisException)))
            .Select(t => new object[] { t.Name });

        private static readonly Dictionary<string, WebUntisException> Samples = new WebUntisException[]
        {
            new WebUntisNotAuthenticatedException("m"),
            new WebUntisTimeoutException("m", TimeSpan.FromSeconds(30)),
            new WebUntisConnectionException("https://server", Inner, "m"),
            new WebUntisSerializationException("m", Inner),
            new WebUntisServerException("m", -8504, "bad credentials", "data"),
            new WebUntisHttpException("m", HttpStatusCode.NotFound, "Not Found", "body"),
            new WebUntisApiException("m", HttpStatusCode.NotFound, "Not Found", "body", "message"),
            new WebUntisAuthenticationException("m", HttpStatusCode.Unauthorized, "Unauthorized", "body"),
        }.ToDictionary(e => e.GetType().Name);

        [Theory]
        [MemberData(nameof(AllExceptionTypes))]
        public void EveryException_ContainsMethodAndMessage(string type)
        {
            WebUntisException ex = Samples[type];

            Assert.Equal("m", ex.Method);
            Assert.Contains("'m'", ex.Message);
        }

        [Fact]
        public void ConnectionException_ContainsServerAndCause()
        {
            var ex = Assert.IsType<WebUntisConnectionException>(Samples["WebUntisConnectionException"]);

            Assert.Equal("https://server", ex.Server);
            Assert.Same(Inner, ex.InnerException);
            Assert.Contains("Ursache", ex.Message);
        }

        [Fact]
        public void SerializationException_ContainsCause()
        {
            Assert.Same(Inner, Samples["WebUntisSerializationException"].InnerException);
        }

        [Fact]
        public void ServerException_ContainsCodeAndData()
        {
            var ex = Assert.IsType<WebUntisServerException>(Samples["WebUntisServerException"]);

            Assert.Equal(-8504, ex.ErrorCode);
            Assert.Equal("data", ex.ErrorData);
            Assert.Contains("bad credentials", ex.Message);
        }

        [Fact]
        public void HttpException_ContainsStatusAndBody()
        {
            var ex = Assert.IsType<WebUntisHttpException>(Samples["WebUntisHttpException"]);

            Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
            Assert.Equal("Not Found", ex.ReasonPhrase);
            Assert.Equal("body", ex.ResponseBody);
            Assert.Contains("404", ex.Message);
        }

        [Fact]
        public void TimeoutException_ContainsTimeout()
        {
            var ex = Assert.IsType<WebUntisTimeoutException>(Samples["WebUntisTimeoutException"]);

            Assert.Equal(TimeSpan.FromSeconds(30), ex.Timeout);
        }
    }
}
