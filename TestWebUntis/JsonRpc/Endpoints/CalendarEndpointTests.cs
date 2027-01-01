using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Endpoints
{
    public class CalendarEndpointTests : EndpointTestBase
    {
        private const string Year2010 = """{"id":10,"name":"2010/2011","startDate":20100830,"endDate":20110731}""";
        private const string Year2011 = """{"id":11,"name":"2011/2012","startDate":20110905,"endDate":20120729}""";

        [Fact]
        public async Task GetHolidays_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":44,"name":"Natio","longName":"Nationalfeiertag","startDate":20101026,"endDate":20101027}]
                """);

            var holiday = Assert.Single(await api.Client.GetHolidaysAsync());

            AssertRequest(api, "getHolidays", "{}");
            Assert.Equal(44, holiday.Id);
            Assert.Equal("Natio", holiday.Name);
            Assert.Equal("Nationalfeiertag", holiday.LongName);
            Assert.Equal(new DateTime(2010, 10, 26), holiday.StartDate);
            Assert.Equal(new DateTime(2010, 10, 27), holiday.EndDate);
        }

        [Fact]
        public async Task GetTimegrid_MapsDaysAndUnits()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"day":2,"timeUnits":[{"startTime":800,"endTime":850},{"startTime":1000,"endTime":1050}]},{"day":3}]
                """);

            var days = await api.Client.GetTimegridAsync();

            AssertRequest(api, "getTimegridUnits", "{}");
            Assert.Equal(2, days[0].Day);
            Assert.Equal(2, days[0].TimeUnits.Count);
            Assert.Equal(Time(8, 0), days[0].TimeUnits[0].StartTime);
            Assert.Equal(Time(8, 50), days[0].TimeUnits[0].EndTime);
            Assert.Equal(Time(10, 0), days[0].TimeUnits[1].StartTime);
            Assert.Empty(days[1].TimeUnits);
        }

        [Fact]
        public async Task GetStatusData_MapsTypesAndCodes()
        {
            using var api = await TestApi.WithResultAsync("""
                {"lstypes":[{"ls":{"foreColor":"000000","backColor":"ee7f00"}},{"oh":{"foreColor":"e6e3e1","backColor":"250eee"}}],
                 "codes":[{"cancelled":{"foreColor":"000000","backColor":"b1b3b4"}}]}
                """);

            var status = await api.Client.GetStatusDataAsync();

            AssertRequest(api, "getStatusData", "{}");
            Assert.Equal(new[] { "ls", "oh" }, status.LessonTypes.Select(t => t.Key));
            Assert.Equal("000000", status.LessonTypes[0].ForeColor);
            Assert.Equal("ee7f00", status.LessonTypes[0].BackColor);
            var code = Assert.Single(status.Codes);
            Assert.Equal("cancelled", code.Key);
            Assert.Equal("b1b3b4", code.BackColor);
        }

        [Fact]
        public async Task GetStatusData_AcceptsMissingListsAndColors()
        {
            using var api = await TestApi.WithResultAsync("""{"codes":[{"irregular":null}]}""");

            var status = await api.Client.GetStatusDataAsync();

            Assert.Empty(status.LessonTypes);
            Assert.Null(Assert.Single(status.Codes).BackColor);
        }

        [Theory]
        [InlineData("[" + Year2010 + "]")]
        [InlineData(Year2010)]
        public async Task GetCurrentSchoolyear_AcceptsArrayAndObject(string result)
        {
            using var api = await TestApi.WithResultAsync(result);

            var year = await api.Client.GetCurrentSchoolyearAsync();

            AssertRequest(api, "getCurrentSchoolyear", "{}");
            Assert.Equal(10, year.Id);
            Assert.Equal("2010/2011", year.Name);
            Assert.Equal(new DateTime(2010, 8, 30), year.StartDate);
            Assert.Equal(new DateTime(2011, 7, 31), year.EndDate);
        }

        [Fact]
        public async Task GetCurrentSchoolyear_EmptyArray_ReturnsNull()
        {
            using var api = await TestApi.WithResultAsync("[]");

            Assert.Null(await api.Client.GetCurrentSchoolyearAsync());
        }

        [Fact]
        public async Task GetSchoolyears_ReturnsAllYears()
        {
            using var api = await TestApi.WithResultAsync("[" + Year2010 + "," + Year2011 + "]");

            var years = await api.Client.GetSchoolyearsAsync();

            AssertRequest(api, "getSchoolyears", "{}");
            Assert.Equal(new[] { 10, 11 }, years.Select(y => y.Id));
            Assert.Equal(new DateTime(2012, 7, 29), years[1].EndDate);
        }
    }
}
