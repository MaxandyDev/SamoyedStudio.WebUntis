using WebUntis.JsonRpc.Domain.Enums;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Endpoints
{
    public class PersonAndImportEndpointTests : EndpointTestBase
    {
        [Theory]
        [InlineData(EPersonType.Teacher, 2)]
        [InlineData(EPersonType.Student, 5)]
        public async Task GetPersonId_SendsPerson_AndReturnsId(EPersonType type, int apiType)
        {
            using var api = await TestApi.WithResultAsync("4711");

            Assert.Equal(4711, await api.Client.GetPersonIdAsync(type, "Talisker", "James", 20050315));

            AssertRequest(api, "getPersonId", $$"""{"type":{{apiType}},"sn":"Talisker","fn":"James","dob":20050315}""");
        }

        [Fact]
        public async Task GetPersonId_NotFound_ReturnsZero()
        {
            using var api = await TestApi.WithResultAsync("0");

            Assert.Equal(0, await api.Client.GetPersonIdAsync(EPersonType.Student, "Talisker", "James"));

            AssertRequest(api, "getPersonId", """{"type":5,"sn":"Talisker","fn":"James","dob":0}""");
        }

        [Fact]
        public async Task GetLatestImportTime_ReturnsRawValue()
        {
            using var api = await TestApi.WithResultAsync("1420070400000");

            Assert.Equal(1420070400000, await api.Client.GetLatestImportTimeAsync());

            AssertRequest(api, "getLatestImportTime", "{}");
        }

        [Theory]
        [InlineData("1420070400")]
        [InlineData("1420070400000")]
        public async Task GetLatestImportDateTime_RecognizesSecondsAndMilliseconds(string timestamp)
        {
            using var api = await TestApi.WithResultAsync(timestamp);

            DateTime time = await api.Client.GetLatestImportDateTimeAsync();

            AssertRequest(api, "getLatestImportTime", "{}");
            Assert.Equal(new DateTime(2015, 1, 1, 0, 0, 0, DateTimeKind.Utc), time);
            Assert.Equal(DateTimeKind.Utc, time.Kind);
        }
    }
}
