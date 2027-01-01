using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Domain.Enums;
using WebUntis.Tests.OneRoster.Support;

namespace WebUntis.Tests.OneRoster
{
    public class EntityMappingTests
    {
        private const string Base = "\"sourcedId\":\"id1\",\"status\":\"active\",\"dateLastModified\":\"2025-09-01T08:00:00Z\"";

        private static void AssertBase(OneRosterEntity entity)
        {
            Assert.Equal("id1", entity.SourcedId);
            Assert.Equal(ERecordStatus.Active, entity.Status);
            Assert.Equal(new DateTimeOffset(2025, 9, 1, 8, 0, 0, TimeSpan.Zero), entity.LastModified);
        }

        private static void AssertReference(string id, string type, EntityReference reference)
        {
            Assert.Equal(id, reference.SourcedId);
            Assert.Equal(type, reference.Type);
            Assert.Equal("https://x/" + id, reference.Href);
        }

        private static string Ref(string id, string type) => $$"""{"href":"https://x/{{id}}","sourcedId":"{{id}}","type":"{{type}}"}""";

        [Fact]
        public async Task User_AllFields()
        {
            using var api = new OneRosterFixture($$$"""
                {"user":{{{{Base}}},"username":"bach","userIds":[{"type":"person-id","identifier":42},{"type":"national_id","identifier":"N1"},null],
                "enabledUser":"true","givenName":"Anna","middleName":"M","familyName":"Bach","role":"student","identifier":"i1","email":"a@example.com",
                "sms":"1","phone":"2","agents":[{{{Ref("p1", "user")}}}],"orgs":[{{{Ref("o1", "org")}}},null],"grades":["9",null,""],"password":"ignored",
                "metadata":{"Sex":"female","groups":[1,2],"flag":true,"none":null} } }
                """);

            User user = await api.Client.Users.GetAsync("id1");

            AssertBase(user);
            Assert.Equal("bach", user.Username);
            Assert.True(user.IsEnabled);
            Assert.Equal("Anna", user.GivenName);
            Assert.Equal("M", user.MiddleName);
            Assert.Equal("Bach", user.FamilyName);
            Assert.Equal(EUserRole.Student, user.Role);
            Assert.Equal("i1", user.Identifier);
            Assert.Equal("a@example.com", user.Email);
            Assert.Equal("1", user.Sms);
            Assert.Equal("2", user.Phone);
            AssertReference("p1", "user", Assert.Single(user.Agents));
            AssertReference("o1", "org", Assert.Single(user.Organizations));
            Assert.Equal(new[] { "9" }, user.Grades);
            Assert.Equal("42", user.GetUserId(UserIdentifierTypes.PersonId));
            Assert.Equal("N1", user.GetUserId(UserIdentifierTypes.NationalId));
            Assert.Null(user.GetUserId(UserIdentifierTypes.ShortName));
            Assert.Equal("female", user.Metadata["sex"]);
            Assert.Equal("[1,2]", user.Metadata["groups"]);
            Assert.Equal("true", user.Metadata["flag"]);
            Assert.Null(user.Metadata["none"]);
        }

        [Fact]
        public async Task Organization_AllFields()
        {
            using var api = new OneRosterFixture(
                $$$"""{"org":{{{{Base}}},"name":"School","type":"school","identifier":"S1","parent":{{{Ref("p", "org")}}},"children":[{{{Ref("c", "org")}}}]}}""");

            Organization school = await api.Client.Schools.GetAsync("id1");

            AssertBase(school);
            Assert.Equal("School", school.Name);
            Assert.Equal(EOrganizationType.School, school.Type);
            Assert.Equal("S1", school.Identifier);
            AssertReference("p", "org", school.Parent);
            AssertReference("c", "org", Assert.Single(school.Children));
        }

        [Fact]
        public async Task Class_AllFields()
        {
            using var api = new OneRosterFixture($$$"""
                {"class":{{{{Base}}},"title":"Biology","classCode":"BIO","classType":"scheduled","location":"R1","grades":["9"],"subjects":["Biology"],
                "subjectCodes":["B"],"periods":[3],"course":{{{Ref("k", "course")}}},"school":{{{Ref("s", "org")}}},"terms":[{{{Ref("t", "academicSession")}}}]}}
                """);

            RosterClass lesson = await api.Client.Classes.GetAsync("id1");

            AssertBase(lesson);
            Assert.Equal("Biology", lesson.Title);
            Assert.Equal("BIO", lesson.ClassCode);
            Assert.Equal(EClassType.Scheduled, lesson.ClassType);
            Assert.Equal("R1", lesson.Location);
            Assert.Equal(new[] { "9" }, lesson.Grades);
            Assert.Equal(new[] { "Biology" }, lesson.Subjects);
            Assert.Equal(new[] { "B" }, lesson.SubjectCodes);
            Assert.Equal(new[] { "3" }, lesson.Periods);
            AssertReference("k", "course", lesson.Course);
            AssertReference("s", "org", lesson.School);
            AssertReference("t", "academicSession", Assert.Single(lesson.Terms));
        }

        [Fact]
        public async Task AcademicSession_AllFields()
        {
            using var api = new OneRosterFixture($$$"""
                {"academicSession":{{{{Base}}},"title":"2025/2026","startDate":"2025-09-01","endDate":"2026-07-31","type":"schoolYear","schoolYear":2026,
                "parent":{{{Ref("p", "academicSession")}}},"children":[{{{Ref("c", "academicSession")}}}]}}
                """);

            AcademicSession year = await api.Client.AcademicSessions.GetAsync("id1");

            AssertBase(year);
            Assert.Equal("2025/2026", year.Title);
            Assert.Equal(new DateOnly(2025, 9, 1), year.StartDate);
            Assert.Equal(new DateOnly(2026, 7, 31), year.EndDate);
            Assert.Equal(EAcademicSessionType.SchoolYear, year.Type);
            Assert.Equal("2026", year.SchoolYear);
            AssertReference("p", "academicSession", year.Parent);
            AssertReference("c", "academicSession", Assert.Single(year.Children));
        }

        [Fact]
        public async Task Enrollment_AllFields()
        {
            using var api = new OneRosterFixture($$$"""
                {"enrollment":{{{{Base}}},"user":{{{Ref("u", "user")}}},"class":{{{Ref("c", "class")}}},"school":{{{Ref("s", "org")}}},"role":"teacher",
                "primary":true,"beginDate":"2025-09-01","endDate":"2026-01-31"}}
                """);

            Enrollment enrollment = await api.Client.Enrollments.GetAsync("id1");

            AssertBase(enrollment);
            AssertReference("u", "user", enrollment.User);
            AssertReference("c", "class", enrollment.Class);
            AssertReference("s", "org", enrollment.School);
            Assert.Equal(EUserRole.Teacher, enrollment.Role);
            Assert.True(enrollment.IsPrimary);
            Assert.Equal(new DateOnly(2025, 9, 1), enrollment.BeginDate);
            Assert.Equal(new DateOnly(2026, 1, 31), enrollment.EndDate);
        }

        [Fact]
        public async Task MissingFields_ResultInEmptyValues()
        {
            using var api = new OneRosterFixture("""{"users":[{"role":"janitor","status":"1","metadata":[]}]}""");

            User user = Assert.Single(await api.Client.Users.GetAllAsync());

            Assert.Equal("", user.SourcedId);
            Assert.Equal(EUserRole.Unknown, user.Role);
            Assert.Equal(ERecordStatus.Unknown, user.Status);
            Assert.Null(user.LastModified);
            Assert.Null(user.IsEnabled);
            Assert.Empty(user.UserIds);
            Assert.Empty(user.Organizations);
            Assert.Empty(user.Grades);
            Assert.Empty(user.Metadata);
        }

        [Theory]
        [InlineData("student", EUserRole.Student)]
        [InlineData("teacher", EUserRole.Teacher)]
        [InlineData("administrator", EUserRole.Administrator)]
        [InlineData("parent", EUserRole.Parent)]
        [InlineData("aide", EUserRole.Aide)]
        public async Task Roles(string text, EUserRole expected)
        {
            using var api = new OneRosterFixture($$"""{"users":[{"role":"{{text}}","status":"tobedeleted"}]}""");

            User user = Assert.Single(await api.Client.Users.GetAllAsync());

            Assert.Equal(expected, user.Role);
            Assert.Equal(ERecordStatus.ToBeDeleted, user.Status);
        }

        [Theory]
        [InlineData("students")]
        [InlineData("users")]
        public async Task BothEnvelopeNames_AreAccepted(string envelope)
        {
            using var api = new OneRosterFixture($$"""{"{{envelope}}":[{"sourcedId":"1"}]}""");

            Assert.Single(await api.Client.Students.GetAllAsync());
        }
    }
}
