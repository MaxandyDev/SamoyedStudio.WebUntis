using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Queries;
using WebUntis.Tests.Platform.Support;

namespace WebUntis.Tests.Platform
{
    public class TeacherAbsenceTests
    {
        [Fact]
        public async Task Query_AllParameters()
        {
            using var api = new PlatformFixture("""{"absences":[]}""");

            await api.Client.TeacherAbsences.GetAllAsync(new TeacherAbsenceQuery
            {
                Start = new DateOnly(2026, 2, 21), End = new DateOnly(2026, 2, 22), ChangedAfter = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                TeacherId = 1, ReasonId = 2, IncludeDeleted = true
            });

            Assert.Equal(PlatformFixture.BaseUrl + "v1/teacher-absence?start=2026-02-21&end=2026-02-22&dateLastModifiedAfter=2026-01-01T00%3A00%3A00"
                + "&teacherId=1&reasonId=2&includeDeleted=true", api.Server.LastCall.Url);
        }

        [Fact]
        public async Task FromExisting_KeepsAllValues()
        {
            using var api = new PlatformFixture(PlatformCalls.Find("teacher absence").Response);
            TeacherAbsenceInput input = TeacherAbsenceInput.FromExisting(await api.Client.TeacherAbsences.GetAsync(42));

            await api.Client.TeacherAbsences.UpdateAsync(42, input);

            Assert.Equal("""{"start":"2026-02-21T08:00:00","end":"2026-02-22T12:00:00","reasonId":3,"note":"n"}""", api.Server.LastCall.Body);
            Assert.DoesNotContain("n\"", input.ToString());
        }

        [Fact]
        public async Task Delete_SendsNoBody()
        {
            using var api = new PlatformFixture(PlatformCalls.Find("teacher absence").Response);

            await api.Client.TeacherAbsences.DeleteAsync(42);

            Assert.Null(api.Server.LastCall.Body);
        }

        [Fact]
        public async Task InvalidInput_IsRejectedBeforeSending()
        {
            using var api = new PlatformFixture();
            var input = new TeacherAbsenceInput { Start = new DateTime(2026, 1, 2), End = new DateTime(2026, 1, 1) };

            await Assert.ThrowsAsync<ArgumentNullException>(() => api.Client.TeacherAbsences.CreateAsync(1, null));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Client.TeacherAbsences.CreateAsync(1, input));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Client.TeacherAbsences.UpdateAsync(1, input));
            Assert.Empty(api.Server.TokenCalls);
        }
    }
}
