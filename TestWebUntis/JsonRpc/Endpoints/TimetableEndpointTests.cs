using WebUntis.JsonRpc.Application.Commands;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Domain.Enums;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Endpoints
{
    public class TimetableEndpointTests : EndpointTestBase
    {
        [Fact]
        public async Task GetTimetable_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":125043,"date":20110117,"startTime":800,"endTime":850,"kl":[{"id":71}],"te":[{"id":23}],
                  "su":[{"id":13}],"ro":[{"id":1},{"id":2}],"lstype":"ex","code":"irregular","lstext":"Text",
                  "statflags":"@","activityType":"Unterricht"}]
                """);

            var period = Assert.Single(await api.Client.GetTimetableAsync(71, EElementType.Klasse));

            AssertRequest(api, "getTimetable", """{"id":71,"type":1}""");
            Assert.Equal(125043, period.Id);
            Assert.Equal(new DateTime(2011, 1, 17), period.Date);
            Assert.Equal(Time(8, 0), period.StartTime);
            Assert.Equal(Time(8, 50), period.EndTime);
            Assert.Equal(new[] { 71 }, period.KlassenIds);
            Assert.Equal(new[] { 23 }, period.TeacherIds);
            Assert.Equal(new[] { 13 }, period.SubjectIds);
            Assert.Equal(new[] { 1, 2 }, period.RoomIds);
            Assert.Equal(ELessonType.Examination, period.LessonType);
            Assert.Equal(EPeriodCode.Irregular, period.Code);
            Assert.Equal("Text", period.LessonText);
            Assert.Equal("@", period.StatFlags);
            Assert.Equal("Unterricht", period.ActivityType);
        }

        [Fact]
        public async Task GetTimetable_OmittedFields_UseDefaults()
        {
            using var api = await TestApi.WithResultAsync("""[{"id":1,"date":20110117,"startTime":800,"endTime":850}]""");

            var period = Assert.Single(await api.Client.GetTimetableAsync(1, EElementType.Room));

            Assert.Empty(period.KlassenIds);
            Assert.Empty(period.TeacherIds);
            Assert.Empty(period.SubjectIds);
            Assert.Empty(period.RoomIds);
            Assert.Empty(period.Klassen);
            Assert.Equal(ELessonType.Lesson, period.LessonType);
            Assert.Equal(EPeriodCode.Regular, period.Code);
            Assert.Null(period.LessonText);
            Assert.Null(period.LessonNumber);
        }

        [Theory]
        [InlineData(EElementType.Klasse, 1)]
        [InlineData(EElementType.Teacher, 2)]
        [InlineData(EElementType.Subject, 3)]
        [InlineData(EElementType.Room, 4)]
        [InlineData(EElementType.Student, 5)]
        public async Task GetTimetable_SendsTypeAndDates(EElementType type, int apiType)
        {
            using var api = await TestApi.WithResultAsync("[]");

            Assert.Empty(await api.Client.GetTimetableAsync(5, type, 20250113, 20250117));

            AssertRequest(api, "getTimetable",
                $$"""{"id":5,"type":{{apiType}},"startDate":20250113,"endDate":20250117}""");
        }

        [Fact]
        public async Task GetTimetableCustomizable_SendsAllOptions()
        {
            using var api = await TestApi.WithResultAsync("[]");

            await api.Client.GetTimetableCustomizableAsync(new GetTimetableCustomizableCommand.TimetableCustomizableOptions
            {
                Element = new GetTimetableCustomizableCommand.TimetableElement("1a_ext", EElementType.Klasse, EKeyType.ExternalKey),
                StartDate = 20150515,
                EndDate = 20150516,
                OnlyBaseTimetable = false,
                ShowBooking = true,
                ShowInfo = true,
                ShowSubstText = true,
                ShowLsText = true,
                ShowLsNumber = true,
                ShowStudentgroup = true,
                KlasseFields = new List<string> { "id", "name", "longname", "externalkey" },
                RoomFields = new List<string> { "id" },
                SubjectFields = new List<string> { "longname" },
                TeacherFields = new List<string> { "id", "name" }
            });

            AssertRequest(api, "getTimetable", """
                {"options":{"element":{"id":"1a_ext","type":1,"keyType":"externalkey"},"startDate":20150515,"endDate":20150516,
                 "onlyBaseTimetable":false,"showBooking":true,"showInfo":true,"showSubstText":true,"showLsText":true,
                 "showLsNumber":true,"showStudentgroup":true,"klasseFields":["id","name","longname","externalkey"],
                 "roomFields":["id"],"subjectFields":["longname"],"teacherFields":["id","name"]}}
                """);
        }

        [Theory]
        [InlineData(EKeyType.Id, """{"options":{"element":{"id":71,"type":1}}}""")]
        [InlineData(EKeyType.Name, """{"options":{"element":{"id":71,"type":1,"keyType":"name"}}}""")]
        public async Task GetTimetableCustomizable_OmitsUnsetOptions(EKeyType keyType, string expected)
        {
            using var api = await TestApi.WithResultAsync("[]");

            await api.Client.GetTimetableCustomizableAsync(new GetTimetableCustomizableCommand.TimetableCustomizableOptions
            {
                Element = new GetTimetableCustomizableCommand.TimetableElement(71, EElementType.Klasse, keyType)
            });

            AssertRequest(api, "getTimetable", expected);
        }

        [Fact]
        public async Task GetTimetableCustomizable_MapsAllExtraFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":74,"date":20150515,"startTime":855,"endTime":940,
                  "kl":[{"id":1,"name":"1a","longname":"Klasse 1a (Gauss)","externalkey":"1a_ext"}],
                  "te":[{"id":7,"name":"Nobel"}],"su":[{"longname":"Mathematik"}],"ro":[{"id":15}],
                  "statflags":"@","lsnumber":700,"lstext":"Sample Lesson Text.","info":"Info","substText":"Vertretung",
                  "sg":"Rel_1a","bkRemark":"Bemerkung","bkText":"Buchung"}]
                """);

            var period = Assert.Single(await ApiCustomizable(api));

            var klasse = Assert.Single(period.Klassen);
            Assert.Equal(1, klasse.Id);
            Assert.Equal("1a", klasse.Name);
            Assert.Equal("Klasse 1a (Gauss)", klasse.LongName);
            Assert.Equal("1a_ext", klasse.ExternalKey);
            Assert.Equal("Nobel", Assert.Single(period.Teachers).Name);
            Assert.Equal("Mathematik", Assert.Single(period.Subjects).LongName);
            Assert.Equal(15, Assert.Single(period.Rooms).Id);
            Assert.Equal("Sample Lesson Text.", period.LessonText);
            Assert.Equal(700, period.LessonNumber);
            Assert.Equal("Info", period.Info);
            Assert.Equal("Vertretung", period.SubstitutionText);
            Assert.Equal("Rel_1a", period.StudentGroup);
            Assert.Equal("Bemerkung", period.BookingRemark);
            Assert.Equal("Buchung", period.BookingText);
        }

        [Fact]
        public async Task GetTimetableCustomizable_WithoutIdField_HasNoZeroIds()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":74,"date":20150515,"startTime":855,"endTime":940,"te":[{"name":"Nobel"},{"name":"Curie"}]}]
                """);

            var period = Assert.Single(await ApiCustomizable(api));

            Assert.Empty(period.TeacherIds);
            Assert.Equal(new[] { "Nobel", "Curie" }, period.Teachers.Select(t => t.Name));
            Assert.All(period.Teachers, t => Assert.Null(t.Id));
        }

        [Fact]
        public async Task GetTimetableWithAbsences_SendsAllOptions()
        {
            using var api = await TestApi.WithResultAsync("""{"periodsWithAbsences":[]}""");

            Assert.Empty(await api.Client.GetTimetableWithAbsencesAsync(20150105, 20150111,
                new List<string> { "1", "stud02" }, includeFormerlyActiveStudents: true, includeExtraProperties: true));

            AssertRequest(api, "getTimetableWithAbsences", """
                {"options":{"startDate":20150105,"endDate":20150111,"students":["1","stud02"],
                 "includeFormerlyActiveStudents":true,"includeExtraProperties":true}}
                """);
        }

        [Fact]
        public async Task GetTimetableWithAbsences_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                {"periodsWithAbsences":[
                 {"date":20150105,"startTime":800,"endTime":850,"studentId":"stud01","subjectId":"subject01",
                  "teacherIds":["teacher01"],"studentGroup":"sg01","status":"irregular","absenceReason":"Illness",
                  "absentTime":50,"excuseStatus":"entschuldigt","user":"admin_ext","checked":true,"invalid":true,
                  "counts":true,"excused":false,"absenceId":5000000000,"studentGroupExternKey":"sgext","periodId":6000000000,"online":true},
                 {"date":20150105,"startTime":855,"endTime":945,"studentId":"stud01","checked":false}]}
                """);

            var periods = await api.Client.GetTimetableWithAbsencesAsync(20150105, 20150111);

            AssertRequest(api, "getTimetableWithAbsences", """
                {"options":{"startDate":20150105,"endDate":20150111,
                 "includeFormerlyActiveStudents":false,"includeExtraProperties":false}}
                """);
            var p = periods[0];
            Assert.Equal(new DateTime(2015, 1, 5), p.Date);
            Assert.Equal(Time(8, 0), p.StartTime);
            Assert.Equal(Time(8, 50), p.EndTime);
            Assert.Equal("stud01", p.StudentId);
            Assert.Equal("subject01", p.SubjectId);
            Assert.Equal(new[] { "teacher01" }, p.TeacherIds);
            Assert.Equal("sg01", p.StudentGroup);
            Assert.Equal("irregular", p.Status);
            Assert.Equal("Illness", p.AbsenceReason);
            Assert.Equal(50, p.AbsentTime);
            Assert.Equal("entschuldigt", p.ExcuseStatus);
            Assert.Equal("admin_ext", p.User);
            Assert.True(p.Checked);
            Assert.True(p.Invalid);
            Assert.True(p.Counts);
            Assert.False(p.Excused);
            Assert.Equal(5000000000, p.AbsenceId);
            Assert.Equal("sgext", p.StudentGroupExternKey);
            Assert.Equal(6000000000, p.PeriodId);
            Assert.True(p.Online);

            Assert.Empty(periods[1].TeacherIds);
            Assert.False(periods[1].Checked);
            Assert.Null(periods[1].AbsentTime);
            Assert.Null(periods[1].Counts);
            Assert.Null(periods[1].Excused);
            Assert.Null(periods[1].AbsenceId);
            Assert.Null(periods[1].Online);
        }

        [Fact]
        public async Task GetTimetableWithAbsences_MissingList_ReturnsEmptyList()
        {
            using var api = await TestApi.WithResultAsync("{}");

            Assert.Empty(await api.Client.GetTimetableWithAbsencesAsync(20150105, 20150111));
        }

        private static Task<List<Period>> ApiCustomizable(TestApi api)
            => api.Client.GetTimetableCustomizableAsync(new GetTimetableCustomizableCommand.TimetableCustomizableOptions
            {
                Element = new GetTimetableCustomizableCommand.TimetableElement(1, EElementType.Klasse)
            });
    }
}
