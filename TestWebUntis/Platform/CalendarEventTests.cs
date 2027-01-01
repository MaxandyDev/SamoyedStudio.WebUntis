using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Enums;
using WebUntis.Tests.Platform.Support;

namespace WebUntis.Tests.Platform
{
    public class CalendarEventTests
    {
        private static readonly CalendarEventInput Event = new()
        {
            EventId = "e1",
            Time = EventTime.AllDay(new DateOnly(2026, 2, 21)),
            Audiences = new[] { EventAudience.All(EEventAudience.School) },
            Summary = "s"
        };

        private static async Task<string> SendAsync(CalendarEventChanges changes)
        {
            using var api = new PlatformFixture("");
            Assert.True(await api.Client.CalendarEvents.ApplyAsync(changes));
            return api.Server.LastCall.Body;
        }

        private static async Task<string> DatesAsync(EventTime time)
        {
            string body = await SendAsync(new CalendarEventChanges { Add = new[] { Event with { Time = time } } });
            return body[body.IndexOf("{\"startDate", StringComparison.Ordinal)..(body.IndexOf('}') + 1)];
        }

        [Fact]
        public async Task AllFields()
        {
            string body = await SendAsync(new CalendarEventChanges
            {
                Add = new[]
                {
                    Event with
                    {
                        Audiences = new[]
                        {
                            EventAudience.Only(EEventAudience.Teacher, new long[] { 1, 2, 1 }), EventAudience.Only(EEventAudience.Admin, new long[] { 3 })
                        },
                        Status = ECalendarEventStatus.Tentative, Description = "d", CalendarGroup = "g", Color = "#FF0000",
                        Link = new Uri("https://example.com/e1"), LocationId = 5
                    }
                },
                Update = new[] { Event with { EventId = "e2", Location = "Gym" } },
                Delete = new[] { "e3" }
            });

            const string dates = "\"dates\":{\"startDate\":\"2026-02-21\",\"endDate\":\"2026-02-21\"}";
            const string content = "\"status\":\"TENTATIVE\",\"summary\":\"s\",\"description\":\"d\",\"calendar_group\":\"g\",\"color\":\"#FF0000\",\"link\":\"https://example.com/e1\",\"location_id\":5}";
            Assert.Equal("{\"events_add\":[{\"event_id\":\"e1\"," + dates + ",\"element_type\":\"TEACHER\",\"element_ids\":[1,2]," + content
                + ",{\"event_id\":\"e1\"," + dates + ",\"user_role\":\"ADMIN\",\"user_ids\":[3]," + content
                + "],\"events_update\":[{\"event_id\":\"e2\"," + dates + ",\"element_type\":\"SCHOOL\",\"summary\":\"s\",\"location\":\"Gym\"}]"
                + ",\"events_delete\":[\"e3\"]}", body);
        }

        [Fact]
        public async Task Times()
        {
            Assert.Equal("""{"startDate":"2026-02-21","endDate":"2026-02-23"}""",
                await DatesAsync(EventTime.AllDay(new DateOnly(2026, 2, 21), new DateOnly(2026, 2, 23))));
            Assert.Equal("""{"startDate":"2026-02-21","endDate":"2026-02-22","startTime":"15:05","endTime":"01:00"}""",
                await DatesAsync(EventTime.Local(new DateTime(2026, 2, 21, 15, 5, 30), new DateTime(2026, 2, 22, 1, 0, 0))));
            Assert.Equal("""{"startDate":"2026-02-20","endDate":"2026-02-21","startTime":"23:00Z","endTime":"00:30Z"}""",
                await DatesAsync(EventTime.Exact(new DateTimeOffset(2026, 2, 21, 1, 0, 0, TimeSpan.FromHours(2)), new DateTimeOffset(2026, 2, 21, 2, 30, 0, TimeSpan.FromHours(2)))));

            Assert.Throws<ArgumentException>(() => EventTime.AllDay(new DateOnly(2026, 2, 21), new DateOnly(2026, 2, 20)));
            Assert.Throws<ArgumentException>(() => EventTime.Local(new DateTime(2026, 2, 21), new DateTime(2026, 2, 20)));
            Assert.Throws<ArgumentException>(() => EventTime.Exact(DateTimeOffset.UnixEpoch.AddHours(1), DateTimeOffset.UnixEpoch));
        }

        [Theory]
        [InlineData(EEventAudience.School, "element_type", "SCHOOL")]
        [InlineData(EEventAudience.SchoolClass, "element_type", "KLASSE")]
        [InlineData(EEventAudience.StudentGroup, "element_type", "STUDENT_GROUP")]
        [InlineData(EEventAudience.Student, "element_type", "STUDENT")]
        [InlineData(EEventAudience.Teacher, "element_type", "TEACHER")]
        [InlineData(EEventAudience.LegalGuardian, "element_type", "LEGAL_GUARDIAN")]
        [InlineData(EEventAudience.ApprenticeRepresentative, "element_type", "APPRENTICE_REPRESENTATIVE")]
        [InlineData(EEventAudience.Admin, "user_role", "ADMIN")]
        [InlineData(EEventAudience.Directorate, "user_role", "DIRECTORATE")]
        [InlineData(EEventAudience.Staff, "user_role", "STAFF")]
        [InlineData(EEventAudience.Other, "user_role", "OTHER")]
        public async Task WholeGroups(EEventAudience group, string field, string name)
        {
            string body = await SendAsync(new CalendarEventChanges { Add = new[] { Event with { Audiences = new[] { EventAudience.All(group) } } } });

            Assert.Contains($"\"{field}\":\"{name}\",\"summary\"", body);
        }

        [Fact]
        public async Task Departments()
        {
            string body = await SendAsync(new CalendarEventChanges
            {
                Add = new[] { Event with { Audiences = new[] { EventAudience.Only(EEventAudience.Department, new long[] { 1 }) } } }
            });

            Assert.Contains("\"element_type\":\"DEPARTMENT\",\"element_ids\":[1]", body);
        }

        [Fact]
        public void Audience_EmptyListNeverMeansEverybody()
        {
            Assert.Throws<ArgumentException>(() => EventAudience.Only(EEventAudience.Student, Array.Empty<long>()));
            Assert.Throws<ArgumentNullException>(() => EventAudience.Only(EEventAudience.Student, null));
            Assert.Throws<ArgumentException>(() => EventAudience.Only(EEventAudience.School, new long[] { 1 }));
            Assert.Throws<ArgumentException>(() => EventAudience.All(EEventAudience.Department));
            Assert.Throws<ArgumentException>(() => EventAudience.All(EEventAudience.Unknown));
            Assert.Throws<ArgumentException>(() => EventAudience.All((EEventAudience)99));
        }

        [Fact]
        public async Task InvalidEvents_AreRejectedBeforeSending()
        {
            using var api = new PlatformFixture();
            CalendarEventInput[] invalid =
            {
                null, Event with { EventId = " " }, Event with { EventId = new string('x', 256) }, Event with { Summary = "" },
                Event with { Summary = new string('x', 101) }, Event with { Description = new string('x', 2001) }, Event with { CalendarGroup = new string('x', 101) },
                Event with { Location = new string('x', 101) }, Event with { Location = "a", LocationId = 1 }, Event with { Color = "red" }, Event with { Color = "#FF0000\n" },
                Event with { Link = new Uri("/a", UriKind.Relative) }, Event with { Link = new Uri("javascript:alert(1)") }, Event with { Link = new Uri("https://x/" + new string('x', 1000)) },
                Event with { Time = null }, Event with { Audiences = null }, Event with { Audiences = Array.Empty<EventAudience>() }, Event with { Audiences = new EventAudience[] { null } }
            };

            foreach (CalendarEventInput item in invalid)
                await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.CalendarEvents.ApplyAsync(new CalendarEventChanges { Update = new[] { item } }));

            await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.CalendarEvents.ApplyAsync(null));
            await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.CalendarEvents.ApplyAsync(new CalendarEventChanges()));
            await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.CalendarEvents.ApplyAsync(new CalendarEventChanges { Delete = new[] { "" } }));
            await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.CalendarEvents.ApplyAsync(new CalendarEventChanges { Add = new[] { Event, Event } }));
            await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.CalendarEvents.ApplyAsync(new CalendarEventChanges { Add = new[] { Event }, Delete = new[] { "e1" } }));
            Assert.Empty(api.Server.TokenCalls);
        }

        [Fact]
        public async Task DeleteAll_UsesOwnMethod()
        {
            using var api = new PlatformFixture("");

            Assert.True(await api.Client.CalendarEvents.DeleteAllAsync());

            Assert.Equal(HttpMethod.Delete, api.Server.LastCall.Method);
            Assert.Null(api.Server.LastCall.Body);
        }
    }
}
