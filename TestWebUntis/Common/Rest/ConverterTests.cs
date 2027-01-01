using System.Text.Json;
using WebUntis.Common.Infrastructure.Rest;

namespace WebUntis.Tests.Common.Rest
{
    public class ConverterTests
    {
        private sealed record Values(string Text, bool? Flag, DateOnly? Date, DateTimeOffset? Time);

        private static Values Read(string json) => JsonSerializer.Deserialize<Values>(json, RestJson.Options);

        [Theory]
        [InlineData("\"a\"", "a")]
        [InlineData("12", "12")]
        [InlineData("1.50", "1.50")]
        [InlineData("true", "true")]
        [InlineData("null", null)]
        public void Text(string json, string expected) => Assert.Equal(expected, Read($$"""{"text":{{json}}}""").Text);

        [Theory]
        [InlineData("true", true)]
        [InlineData("\"False\"", false)]
        [InlineData("\"\"", null)]
        [InlineData("null", null)]
        public void Flag(string json, bool? expected) => Assert.Equal(expected, Read($$"""{"flag":{{json}}}""").Flag);

        [Theory]
        [InlineData("2025-09-01")]
        [InlineData("2025-09-01T23:30:00+02:00")]
        public void Date(string text) => Assert.Equal(new DateOnly(2025, 9, 1), Read($$"""{"date":"{{text}}"}""").Date);

        [Theory]
        [InlineData("2025-09-01T08:00:00Z")]
        [InlineData("2025-09-01T08:00:00")]
        [InlineData("2025-09-01T10:00:00.000+02:00")]
        public void Time(string text)
            => Assert.Equal(new DateTimeOffset(2025, 9, 1, 8, 0, 0, TimeSpan.Zero), Read($$"""{"time":"{{text}}"}""").Time);

        [Fact]
        public void EmptyValues_AreNull()
        {
            Values values = Read("""{"date":"","time":""}""");

            Assert.Null(values.Date);
            Assert.Null(values.Time);
        }

        [Theory]
        [InlineData("""{"text":[]}""")]
        [InlineData("""{"flag":"yes"}""")]
        [InlineData("""{"flag":1}""")]
        [InlineData("""{"date":"01.09.2025"}""")]
        [InlineData("""{"date":20250901}""")]
        [InlineData("""{"time":"yesterday"}""")]
        [InlineData("""{"time":5}""")]
        public void InvalidValues_Throw(string json) => Assert.Throws<JsonException>(() => Read(json));

        [Fact]
        public void Write_UsesApiFormat()
        {
            string json = JsonSerializer.Serialize(new Values("a", true, new DateOnly(2025, 9, 1),
                new DateTimeOffset(2025, 9, 1, 8, 0, 0, TimeSpan.Zero)), RestJson.Options);

            Assert.Equal("""{"text":"a","flag":true,"date":"2025-09-01","time":"2025-09-01T08:00:00+00:00"}""", json);
            Assert.Equal("{}", JsonSerializer.Serialize(new Values(null, null, null, null), RestJson.Options));
        }
    }
}
