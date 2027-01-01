using WebUntis.JsonRpc.Domain.Enums;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Endpoints
{
    public class SubstitutionAndExamEndpointTests : EndpointTestBase
    {
        [Fact]
        public async Task GetSubstitutions_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"type":"rmchg","lsid":3238,"date":20111115,"startTime":1000,"endTime":1050,"txt":"Raumänderung",
                  "kl":[{"id":132},{"id":131}],"te":[{"id":3,"name":"Neu","externalkey":"neu_ext","orgid":5,"orgname":"Alt","orgexternalkey":"alt_ext"}],
                  "su":[{"id":4}],"ro":[{"id":39,"orgid":26}]},
                 {"type":"shift","lsid":3087,"date":20111116,"startTime":1440,"endTime":1530,
                  "reschedule":{"date":20111115,"startTime":1155,"endTime":1245}}]
                """);

            var substitutions = await api.Client.GetSubstitutionsAsync(20111107, 20111116);

            AssertRequest(api, "getSubstitutions", """{"startDate":20111107,"endDate":20111116,"departmentId":0}""");
            var first = substitutions[0];
            Assert.Equal(ESubstitutionType.Rmchg, first.Type);
            Assert.Equal(3238, first.LessonId);
            Assert.Equal(new DateTime(2011, 11, 15), first.Date);
            Assert.Equal(Time(10, 0), first.StartTime);
            Assert.Equal(Time(10, 50), first.EndTime);
            Assert.Equal("Raumänderung", first.Text);
            Assert.Equal(new[] { 132, 131 }, first.Klassen.Select(k => k.Id));
            var teacher = Assert.Single(first.Teachers);
            Assert.Equal(3, teacher.Id);
            Assert.Equal("Neu", teacher.Name);
            Assert.Equal("neu_ext", teacher.ExternalKey);
            Assert.Equal(5, teacher.OrgId);
            Assert.Equal("Alt", teacher.OrgName);
            Assert.Equal("alt_ext", teacher.OrgExternalKey);
            Assert.Equal(4, Assert.Single(first.Subjects).Id);
            Assert.Equal(26, Assert.Single(first.Rooms).OrgId);
            Assert.Null(first.Reschedule);

            var second = substitutions[1];
            Assert.Empty(second.Klassen);
            Assert.Null(second.Text);
            Assert.Equal(new DateTime(2011, 11, 15), second.Reschedule.Date);
            Assert.Equal(Time(11, 55), second.Reschedule.StartTime);
            Assert.Equal(Time(12, 45), second.Reschedule.EndTime);
        }

        [Fact]
        public async Task GetSubstitutions_SendsDepartment()
        {
            using var api = await TestApi.WithResultAsync("[]");

            Assert.Empty(await api.Client.GetSubstitutionsAsync(20111107, 20111116, 7));

            AssertRequest(api, "getSubstitutions", """{"startDate":20111107,"endDate":20111116,"departmentId":7}""");
        }

        [Fact]
        public async Task GetExams_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":1,"classes":[1],"teachers":[4],"students":[15,23,7],"subject":14,"date":20140729,"startTime":1425,"endTime":1510},
                 {"id":2,"subject":14,"date":20140730,"startTime":800,"endTime":850}]
                """);

            var exams = await api.Client.GetExamsAsync(1, 20140101, 20141231);

            AssertRequest(api, "getExams", """{"examTypeId":"1","startDate":"20140101","endDate":"20141231"}""");
            Assert.Equal(1, exams[0].Id);
            Assert.Equal(new[] { 1 }, exams[0].ClassIds);
            Assert.Equal(new[] { 4 }, exams[0].TeacherIds);
            Assert.Equal(new[] { 15, 23, 7 }, exams[0].StudentIds);
            Assert.Equal(14, exams[0].SubjectId);
            Assert.Equal(new DateTime(2014, 7, 29), exams[0].Date);
            Assert.Equal(Time(14, 25), exams[0].StartTime);
            Assert.Equal(Time(15, 10), exams[0].EndTime);
            Assert.Empty(exams[1].ClassIds);
            Assert.Empty(exams[1].TeacherIds);
            Assert.Empty(exams[1].StudentIds);
        }

        [Fact]
        public async Task GetExamTypes_MapsAllFields()
        {
            // The API documentation contains no sample response; the format is assumed to match the other master data.
            using var api = await TestApi.WithResultAsync("""[{"id":1,"name":"SA","longName":"Schularbeit"}]""");

            var type = Assert.Single(await api.Client.GetExamTypesAsync());

            AssertRequest(api, "getExamTypes", "{}");
            Assert.Equal(1, type.Id);
            Assert.Equal("SA", type.Name);
            Assert.Equal("Schularbeit", type.LongName);
        }
    }
}
