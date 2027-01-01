using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Endpoints
{
    public class MasterDataEndpointTests : EndpointTestBase
    {
        [Fact]
        public async Task GetTeachers_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":1,"name":"Bach","foreName":"Ingeborg","longName":"Bachmann","foreColor":"000001","backColor":"000002"},
                 {"id":2,"name":"Foss","foreName":"Dian","longName":"Fossey"}]
                """);

            var teachers = await api.Client.GetTeachersAsync();

            AssertRequest(api, "getTeachers", "{}");
            Assert.Equal(2, teachers.Count);
            Assert.Equal(1, teachers[0].Id);
            Assert.Equal("Bach", teachers[0].Name);
            Assert.Equal("Ingeborg", teachers[0].ForeName);
            Assert.Equal("Bachmann", teachers[0].LongName);
            Assert.Equal("000001", teachers[0].ForeColor);
            Assert.Equal("000002", teachers[0].BackColor);
            Assert.Null(teachers[1].ForeColor);
            Assert.Null(teachers[1].BackColor);
        }

        [Fact]
        public async Task GetStudents_MapsAllFields_IncludingUmlauts()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":1,"key":"1234567","name":"MüllerAle","foreName":"Alexander","longName":"Müller","gender":"male"}]
                """);

            var student = Assert.Single(await api.Client.GetStudentsAsync());

            AssertRequest(api, "getStudents", "{}");
            Assert.Equal(1, student.Id);
            Assert.Equal("1234567", student.Key);
            Assert.Equal("MüllerAle", student.Name);
            Assert.Equal("Alexander", student.ForeName);
            Assert.Equal("Müller", student.LongName);
            Assert.Equal("male", student.Gender);
        }

        [Fact]
        public async Task GetSchoolClasses_MapsAllFields_MissingReferencesAreNull()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":71,"name":"1A","longName":"Klasse 1A","foreColor":"000001","backColor":"000002","did":2},
                 {"id":72,"name":"1B","longName":"Klasse 1B","teacher1":17,"teacher2":21}]
                """);

            var classes = await api.Client.GetSchoolClassesAsync();

            AssertRequest(api, "getKlassen", "{}");
            Assert.Equal(71, classes[0].Id);
            Assert.Equal("1A", classes[0].Name);
            Assert.Equal("Klasse 1A", classes[0].LongName);
            Assert.Equal("000001", classes[0].ForeColor);
            Assert.Equal("000002", classes[0].BackColor);
            Assert.Equal(2, classes[0].DepartmentId);
            Assert.Null(classes[0].TeacherOneId);
            Assert.Null(classes[0].TeacherTwoId);
            Assert.Null(classes[1].DepartmentId);
            Assert.Equal(17, classes[1].TeacherOneId);
            Assert.Equal(21, classes[1].TeacherTwoId);
        }

        [Fact]
        public async Task GetSchoolClasses_SendsSchoolyearId()
        {
            using var api = await TestApi.WithResultAsync("[]");

            Assert.Empty(await api.Client.GetSchoolClassesAsync(schoolYearId: 10));

            AssertRequest(api, "getKlassen", """{"schoolyearId":10}""");
        }

        [Fact]
        public async Task GetSubjects_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":1,"name":"RK","longName":"Kath.Religion","foreColor":"000001","backColor":"000002"}]
                """);

            var subject = Assert.Single(await api.Client.GetSubjectsAsync());

            AssertRequest(api, "getSubjects", "{}");
            Assert.Equal(1, subject.Id);
            Assert.Equal("RK", subject.Name);
            Assert.Equal("Kath.Religion", subject.LongName);
            Assert.Equal("000001", subject.ForeColor);
            Assert.Equal("000002", subject.BackColor);
        }

        [Fact]
        public async Task GetRooms_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":1,"name":"R1A","longName":"1A","foreColor":"000001","backColor":"000002"}]
                """);

            var room = Assert.Single(await api.Client.GetRoomsAsync());

            AssertRequest(api, "getRooms", "{}");
            Assert.Equal(1, room.Id);
            Assert.Equal("R1A", room.Name);
            Assert.Equal("1A", room.LongName);
            Assert.Equal("000001", room.ForeColor);
            Assert.Equal("000002", room.BackColor);
        }

        [Fact]
        public async Task GetDepartments_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""[{"id":1,"name":"A1","longName":"AAA1"}]""");

            var department = Assert.Single(await api.Client.GetDepartmentsAsync());

            AssertRequest(api, "getDepartments", "{}");
            Assert.Equal(1, department.Id);
            Assert.Equal("A1", department.Name);
            Assert.Equal("AAA1", department.LongName);
        }
    }
}
