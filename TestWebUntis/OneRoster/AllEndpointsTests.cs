using System.Net;
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Domain.Enums;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.Tests.OneRoster.Support;

namespace WebUntis.Tests.OneRoster
{
    /// <summary>Behavior that all 22 endpoints have in common.</summary>
    public class AllEndpointsTests
    {
        public static IEnumerable<object[]> AllCalls => OneRosterCalls.All;
        public static IEnumerable<object[]> ListCalls => OneRosterCalls.Lists;

        private static Task<object> Invoke(OneRosterFixture api, string path, ListQuery query = null, CancellationToken ct = default)
            => OneRosterCalls.Find(path).Invoke(api.Client, query, ct);

        private static string Entries(string envelope, int from, int count)
            => $$"""{"{{envelope}}":[{{string.Join(",", Enumerable.Range(from, count).Select(i => $$"""{"sourcedId":"{{i}}"}"""))}}]}""";

        [Fact]
        public void AllDocumentedEndpoints_AreCovered() => Assert.Equal(22, AllCalls.Count());

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task Address_And_Result(string path)
        {
            OneRosterCall call = OneRosterCalls.Find(path);
            string entry = """{"sourcedId":"x"}""";
            using var api = new OneRosterFixture($$"""{"{{call.Envelope}}":{{(call.IsList ? $"[{entry}]" : entry)}}}""");

            object result = await Invoke(api, path);

            Assert.NotNull(result);
            Assert.Equal(OneRosterFixture.BaseUrl + path + (call.IsList ? "?limit=100&offset=0" : ""), Assert.Single(api.Server.Calls).Url);
            Assert.Equal(HttpMethod.Get, api.Server.LastCall.Method);
            if (call.IsList) Assert.Equal(1, ((System.Collections.ICollection)result).Count);
        }

        [Theory]
        [MemberData(nameof(ListCalls))]
        public async Task Lists_LoadAllPagesWithQuery(string path)
        {
            string envelope = OneRosterCalls.Find(path).Envelope;
            using var api = new OneRosterFixture(Entries(envelope, 0, 2));
            api.Server.Respond(Entries(envelope, 2, 2)).Respond(Entries(envelope, 4, 1));

            object result = await Invoke(api, path, new ListQuery
            {
                Limit = 2, Offset = 10, SortBy = "title", Filter = ApiFilter.Where("status", EFilterOperator.Equal, "active")
            });

            Assert.Equal(5, ((System.Collections.ICollection)result).Count);
            Assert.Equal(new[] { 10, 12, 14 }.Select(o =>
                $"{OneRosterFixture.BaseUrl}{path}?limit=2&offset={o}&sort=title&orderBy=asc&filter=status%3D%27active%27"), api.Server.Calls.Select(c => c.Url));
            Assert.Single(api.Server.TokenCalls);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task ServerError_Throws(string path)
        {
            using var api = new OneRosterFixture();
            api.Server.Respond("""[{"errorCode":404,"codeMajor":"failure","severity":"error","codeMinor":"unknownobject","description":"Not found."}]""", HttpStatusCode.NotFound);

            var ex = await Assert.ThrowsAsync<WebUntisApiException>(() => Invoke(api, path));

            Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
            Assert.Equal("unknownobject", ex.ErrorCode);
            Assert.Equal("GET ims/oneroster/v1p1/" + path, ex.Method);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task LoggingEnabled_ErrorIsLoggedAndReturnsNull(string path)
        {
            using var api = new OneRosterFixture("{}");
            api.Client.EnableLogging = true;

            Assert.Null(await Invoke(api, path));

            Assert.IsType<WebUntisSerializationException>(Assert.Single(api.Logger.Entries, e => e.Level == ELogLevel.Error).Exception);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task Cancellation_ThrowsEvenWithLogging(string path)
        {
            using var api = new OneRosterFixture();
            api.Client.EnableLogging = true;
            api.Server.NeverAnswer = true;
            using var cts = new CancellationTokenSource(20);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Invoke(api, path, ct: cts.Token));
        }

        [Theory]
        [InlineData("users", "{}")]
        [InlineData("users", "null")]
        [InlineData("users", "[]")]
        [InlineData("users", """{"users":null}""")]
        [InlineData("users", """{"users":{}}""")]
        [InlineData("users", """{"users":[null]}""")]
        [InlineData("users", """{"users":[5]}""")]
        [InlineData("users/id%201", """{"user":[]}""")]
        [InlineData("users/id%201", """{"user":null}""")]
        [InlineData("academicSessions", """{"academicSessions":[{"startDate":"soon"}]}""")]
        public async Task UnreadableResponse_ThrowsSerializationException(string path, string body)
        {
            using var api = new OneRosterFixture(body);

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => Invoke(api, path));
        }

        [Fact]
        public async Task GetPage_LoadsOnlyOnePage()
        {
            using var api = new OneRosterFixture(Entries("users", 0, 2));

            var page = await api.Client.Users.GetPageAsync(new ListQuery { Limit = 2, Offset = 4 });

            Assert.Equal(new[] { "0", "1" }, page.Select(u => u.SourcedId));
            Assert.Equal(OneRosterFixture.BaseUrl + "users?limit=2&offset=4", Assert.Single(api.Server.Calls).Url);
            await Assert.ThrowsAsync<ArgumentNullException>(() => api.Client.Users.GetPageAsync(null));
        }

        [Fact]
        public async Task RepeatedPage_ThrowsInsteadOfLoopingForever()
        {
            using var api = new OneRosterFixture(Entries("users", 0, 2));

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Client.Users.GetAllAsync(new ListQuery { Limit = 2 }));
        }

        [Fact]
        public async Task InvalidId_IsTreatedLikeOtherErrors()
        {
            using var api = new OneRosterFixture();

            await Assert.ThrowsAsync<ArgumentException>(() => api.Client.Users.GetAsync(" "));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Client.Students.GetBySchoolAsync(".."));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Client.Enrollments.GetByClassAsync("1", ""));

            api.Client.EnableLogging = true;
            Assert.Null(await api.Client.Users.GetAsync(" "));
            Assert.Null(await api.Client.Students.GetByClassAsync(""));
            Assert.Empty(api.Server.TokenCalls);
        }

        [Fact]
        public void LogSettings_AreApplied()
        {
            using var api = new OneRosterFixture();

            api.Client.SetLogFilePath("a.log");
            api.Client.SetLogLevel(ELogLevel.Error);
            api.Client.ConfigureLogging(o => o.MaxFileSizeBytes = 5);

            Assert.Equal("a.log", api.Logger.Options.FilePath);
            Assert.Equal(ELogLevel.Error, api.Logger.Options.MinimumLevel);
            Assert.Equal(5, api.Logger.Options.MaxFileSizeBytes);
        }
    }
}
