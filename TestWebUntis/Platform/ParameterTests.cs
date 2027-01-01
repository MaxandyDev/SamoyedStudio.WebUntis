using WebUntis.Common.Application.Queries;
using WebUntis.Platform;
using WebUntis.Platform.Application.Queries;
using WebUntis.Tests.Platform.Support;

namespace WebUntis.Tests.Platform
{
    public class ParameterTests
    {
        private static readonly DateTime Start = new(2025, 9, 1);
        private static readonly DateTime End = new(2025, 9, 2);
        private static readonly DateTimeOffset Changed = new(2025, 9, 1, 2, 0, 0, TimeSpan.FromHours(2));
        private static readonly TimetableQuery Query = new() { Start = Start, End = End };

        private static async Task<string> UrlAsync(string response, Func<PlatformClient, Task> call)
        {
            using var api = new PlatformFixture(response);
            await call(api.Client);
            return Uri.UnescapeDataString(api.Server.LastCall.Url[PlatformFixture.BaseUrl.Length..]);
        }

        private static async Task AssertRejectedAsync(Func<PlatformClient, Task> call)
        {
            using var api = new PlatformFixture();
            await Assert.ThrowsAnyAsync<ArgumentException>(() => call(api.Client));
            Assert.Empty(api.Server.TokenCalls);
        }

        [Fact]
        public async Task Timetable_AllParameters()
        {
            string url = await UrlAsync("{}", c => c.Timetable.GetAsync(Query with
            {
                Classes = new long[] { 1, 2, 1 }, Teachers = new long[] { 3 }, Students = new long[] { 4 }, Rooms = new long[] { 5 },
                Lessons = new long[] { 6 }, Periods = new long[] { 7 }, ClassExternKeys = new[] { "a&b" }, TeacherExternKeys = new[] { "t" },
                StudentExternKeys = new[] { "s" }, RoomExternKeys = new[] { "r" }, LessonExternKeys = new[] { "l" },
                ChangedAfter = Changed, UntisDepartmentId = 8, DepartmentExternKey = "d", IncludeStudents = true, Limit = 10, Offset = 11
            }));

            Assert.Equal("v3/timetable?start=2025-09-01T00:00:00&end=2025-09-02T00:00:00&class=1&class=2&teacher=3&student=4&room=5&lesson=6&period=7"
                + "&class_ext=a&b&teacher_ext=t&student_ext=s&room_ext=r&lesson_ext=l&dateLastModifiedAfter=2025-09-01T00:00:00&untisId=8&department_ext=d"
                + "&includeStudents=true&limit=10&offset=11", url);
        }

        [Fact]
        public async Task Timetable_ChangesAloneAreEnough()
        {
            Assert.EndsWith("&dateLastModifiedAfter=2025-09-01T00:00:00", await UrlAsync("{}", c => c.Timetable.GetAsync(Query with { ChangedAfter = Changed })));
        }

        [Fact]
        public async Task Timetable_InvalidQueries_AreRejectedBeforeSending()
        {
            TimetableQuery valid = Query with { Rooms = new long[] { 1 } };

            await AssertRejectedAsync(c => c.Timetable.GetAsync(null));
            await AssertRejectedAsync(c => c.Timetable.GetAsync(Query));
            await AssertRejectedAsync(c => c.Timetable.GetAsync(Query with { UntisDepartmentId = 1, DepartmentExternKey = "d" }));
            await AssertRejectedAsync(c => c.Timetable.GetAsync(valid with { End = Start.AddDays(-1) }));
            await AssertRejectedAsync(c => c.Timetable.GetAsync(valid with { Limit = -1 }));
            await AssertRejectedAsync(c => c.Timetable.GetAsync(valid with { Offset = -1 }));
            await AssertRejectedAsync(c => c.Timetable.GetAsync(Query with { Rooms = Enumerable.Range(1, 51).Select(i => (long)i).ToArray() }));
            await AssertRejectedAsync(c => c.Timetable.GetPeriodsAsync(null));
            await AssertRejectedAsync(c => c.Timetable.GetPeriodsAsync(Array.Empty<long>()));
        }

        [Fact]
        public async Task Periods_OptionalParameters()
        {
            Assert.Equal("v3/timetable/period?includeStudents=true&dateLastModifiedAfter=2025-09-01T00:00:00&period=1",
                await UrlAsync("{}", c => c.Timetable.GetPeriodsAsync(new long[] { 1 }, true, Changed)));
        }

        [Fact]
        public async Task Exams_Changes()
        {
            Assert.Equal("v1/exam?dateLastModifiedAfter=2025-09-01T00:00:00", await UrlAsync("""{"exams":[]}""", c => c.Exams.GetAllAsync(changedAfter: Changed)));
            Assert.Equal("v1/exam-types?dateLastModifiedAfter=2025-09-01T00:00:00", await UrlAsync("""{"examTypes":[]}""", c => c.Exams.GetTypesAsync(Changed)));
        }

        [Fact]
        public async Task Lessons_NeedAnyParameter()
        {
            Assert.Equal("v1/lesson?end=2025-09-01&dateLastModifiedAfter=2025-09-01T00:00:00",
                await UrlAsync("""{"lessons":[]}""", c => c.Lessons.GetAllAsync(end: new DateOnly(2025, 9, 1), changedAfter: Changed)));
            await AssertRejectedAsync(c => c.Lessons.GetAllAsync());
            await AssertRejectedAsync(c => c.Lessons.GetAllAsync(lessonIds: Array.Empty<long>()));
        }

        [Fact]
        public async Task StudentAbsences_Body()
        {
            using var api = new PlatformFixture("""{"studentAbsences":[]}""");

            await api.Client.StudentAbsences.GetAsync(new long[] { 1, 2, 1 }, Start, End);

            Assert.Equal(HttpMethod.Post, api.Server.LastCall.Method);
            Assert.Equal("""{"studentIds":[1,2],"start":"2025-09-01T00:00:00","end":"2025-09-02T00:00:00"}""", api.Server.LastCall.Body);
        }

        [Fact]
        public async Task StudentAbsences_Parameters()
        {
            Assert.Equal("v1/classreg/students/absencetimes?start=2025-09-01T00:00:00&end=2025-09-02T00:00:00&studentExternKey=S1&countingOnly=true",
                await UrlAsync("{}", c => c.StudentAbsences.GetReportByStudentAsync("S1", Start, End, true)));
            Assert.Equal("v1/classreg/students/lessonabsences?lessonId=2&start=2025-09-01T00:00:00&end=2025-09-02T00:00:00",
                await UrlAsync("{}", c => c.StudentAbsences.GetLessonReportAsync(lessonId: 2, start: Start, end: End)));

            await AssertRejectedAsync(c => c.StudentAbsences.GetAsync(null, Start, End));
            await AssertRejectedAsync(c => c.StudentAbsences.GetAsync(Array.Empty<long>(), Start, End));
            await AssertRejectedAsync(c => c.StudentAbsences.GetAsync(Enumerable.Range(1, 1001).Select(i => (long)i), Start, End));
            await AssertRejectedAsync(c => c.StudentAbsences.GetReportByStudentAsync(" ", Start, End));
            await AssertRejectedAsync(c => c.StudentAbsences.GetReportByClassAsync("", Start, End));
            await AssertRejectedAsync(c => c.StudentAbsences.GetLessonReportAsync());
        }

        [Fact]
        public async Task Reasons_Changes()
        {
            Assert.Equal("v1/teacher-absence-reason?dateLastModified=2025-09-01T00:00:00",
                await UrlAsync("""{"absences":[]}""", c => c.TeacherAbsences.GetReasonsAsync(changedAfter: Changed)));
        }

        [Fact]
        public async Task MasterData_PagesAndFilter()
        {
            using var api = new PlatformFixture("""{"rooms":[{"id":1},{"id":2}]}""");
            api.Server.Respond("""{"rooms":[{"id":3}]}""");

            var rooms = await api.Client.Rooms.GetAllAsync(new ListQuery { Limit = 2, Filter = ApiFilter.Raw("active=true") });

            Assert.Equal(new long[] { 1, 2, 3 }, rooms.Select(r => r.Id));
            Assert.Equal(PlatformFixture.BaseUrl + "v1/rooms?limit=2&offset=2&filter=active%3Dtrue", api.Server.LastCall.Url);

            api.Server.Respond("""{"subjects":[]}""");
            Assert.Empty(await api.Client.Subjects.GetPageAsync(new ListQuery { Limit = 5, Offset = 5 }));
            Assert.Equal(PlatformFixture.BaseUrl + "v1/subjects?limit=5&offset=5", api.Server.LastCall.Url);
            await AssertRejectedAsync(c => c.Rooms.GetPageAsync(null));
            await AssertRejectedAsync(c => c.Rooms.GetAsync(""));
        }
    }
}
