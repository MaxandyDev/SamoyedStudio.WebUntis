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

        private enum Kind { Unknown, NormalPeriod, Event }

        private sealed class Defaults
        {
            public Kind Kind { get; init; }
            public Kind? Optional { get; init; }
            public DateTime Local { get; init; }
            public IReadOnlyList<int> List { get; init; } = Array.Empty<int>();
            public string Text { get; init; } = "";
        }

        [Theory]
        [InlineData("\"NORMAL_PERIOD\"", 1)]
        [InlineData("\"event\"", 2)]
        [InlineData("\"NEW_KIND\"", 0)]
        [InlineData("\"2\"", 0)]
        [InlineData("\"\"", 0)]
        [InlineData("null", 0)]
        public void Enum(string json, int expected)
            => Assert.Equal((Kind)expected, JsonSerializer.Deserialize<Defaults>($$"""{"kind":{{json}}}""", RestJson.Options).Kind);

        [Fact]
        public void Null_KeepsDefaultValue()
        {
            var values = JsonSerializer.Deserialize<Defaults>("""{"list":null,"text":null,"optional":null}""", RestJson.Options);

            Assert.Empty(values.List);
            Assert.Equal("", values.Text);
            Assert.Null(values.Optional);
        }

        [Theory]
        [InlineData("2025-09-01T08:00:00", DateTimeKind.Unspecified)]
        [InlineData("2025-09-01T08:00:00+02:00", DateTimeKind.Unspecified)]
        [InlineData("2025-09-01T08:00:00Z", DateTimeKind.Utc)]
        public void LocalTime_IsNeverConverted(string text, DateTimeKind kind)
        {
            DateTime time = JsonSerializer.Deserialize<Defaults>($$"""{"local":"{{text}}"}""", RestJson.Options).Local;

            Assert.Equal(new DateTime(2025, 9, 1, 8, 0, 0), time);
            Assert.Equal(kind, time.Kind);
        }

        [Theory]
        [InlineData("""{"local":"soon"}""")]
        [InlineData("""{"local":""}""")]
        [InlineData("""{"local":5}""")]
        [InlineData("""{"kind":5}""")]
        public void InvalidTimesAndNames_Throw(string json)
            => Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Defaults>(json, RestJson.Options));

        [Fact]
        public void Write_UsesApiFormat()
        {
            string json = JsonSerializer.Serialize(new Values("a", true, new DateOnly(2025, 9, 1),
                new DateTimeOffset(2025, 9, 1, 8, 0, 0, TimeSpan.Zero)), RestJson.Options);

            Assert.Equal("""{"text":"a","flag":true,"date":"2025-09-01","time":"2025-09-01T08:00:00Z"}""", json);
            Assert.Equal("{}", JsonSerializer.Serialize(new Values(null, null, null, null), RestJson.Options));
        }
    }
}
