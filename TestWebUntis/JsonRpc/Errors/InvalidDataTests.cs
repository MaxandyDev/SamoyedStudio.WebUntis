using WebUntis.Common.Domain.Enums;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Errors
{
    public class InvalidDataTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-20250101)]
        [InlineData(20250001)]
        [InlineData(20251301)]
        [InlineData(20250100)]
        [InlineData(20250230)]
        [InlineData(20250229)]
        public async Task InvalidDate_ThrowsSerializationException(int date)
        {
            using var api = await TestApi.WithResultAsync($$"""[{"id":1,"startDate":{{date}},"endDate":20250101}]""");

            var ex = await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Client.GetHolidaysAsync());

            Assert.Equal("getHolidays", ex.Method);
            Assert.IsType<FormatException>(ex.InnerException);
        }

        [Fact]
        public async Task LeapDay_IsValid()
        {
            using var api = await TestApi.WithResultAsync("""[{"id":1,"startDate":20240229,"endDate":20240229}]""");

            Assert.Equal(new DateTime(2024, 2, 29), Assert.Single(await api.Client.GetHolidaysAsync()).StartDate);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(860)]
        [InlineData(2401)]
        public async Task InvalidTime_ThrowsSerializationException(int time)
        {
            using var api = await TestApi.WithResultAsync($$"""[{"day":1,"timeUnits":[{"startTime":{{time}},"endTime":900}]}]""");

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Client.GetTimegridAsync());
        }

        [Theory]
        [InlineData(0, 0, 0)]
        [InlineData(5, 0, 5)]
        [InlineData(2359, 23, 59)]
        [InlineData(2400, 24, 0)]
        public async Task BoundaryTimes_AreValid(int time, int hours, int minutes)
        {
            using var api = await TestApi.WithResultAsync($$"""[{"day":1,"timeUnits":[{"startTime":0,"endTime":{{time}}}]}]""");

            var day = Assert.Single(await api.Client.GetTimegridAsync());

            Assert.Equal(new TimeSpan(hours, minutes, 0), day.TimeUnits[0].EndTime);
        }

        [Fact]
        public async Task NullListItem_ThrowsSerializationException()
        {
            using var api = await TestApi.WithResultAsync("[null]");

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Client.GetTeachersAsync());
        }

        [Fact]
        public async Task ImportTimeOutOfRange_ThrowsSerializationException()
        {
            using var api = await TestApi.WithResultAsync("9000000000000000000");

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Client.GetLatestImportDateTimeAsync());
        }

        [Fact]
        public async Task LoggingEnabled_InvalidDate_DoesNotThrow()
        {
            using var api = await TestApi.WithResultAsync("""[{"id":1}]""");
            api.Client.EnableLogging = true;

            Assert.Null(await api.Client.GetHolidaysAsync());
            Assert.Single(api.Logger.Entries, e => e.Level == ELogLevel.Error);
        }
    }
}
