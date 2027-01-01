using System.Text.Json.Nodes;
using WebUntis.Common.Application.Queries;
using WebUntis.Platform;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Entities.Common;
using WebUntis.Platform.Domain.Enums;
using WebUntis.Tests.Platform.Support;

namespace WebUntis.Tests.Platform
{
    public class MasterDataWriteTests
    {
        private static readonly StudentInput Student = new() { LastName = "Bach", ShortName = "BachA" };

        private static void AssertJson(string expected, string actual)
            => Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)), actual);

        private static async Task AssertRejectedAsync(Func<PlatformClient, Task> call)
        {
            using var api = new PlatformFixture();
            await Assert.ThrowsAnyAsync<ArgumentException>(() => call(api.Client));
            Assert.Empty(api.Server.Calls);
        }

        [Fact]
        public async Task Student_FromExisting_KeepsAllValues()
        {
            using var api = new PlatformFixture(
                """
                {"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachA","externKey":"S1","nationalId":"N1","catalogNumber":3,"attestationRequirement":true,"attestationRequirementSince":"2025-09-02","compulsorySchooling":true,"adult":false,"active":true,"forename":"Anna","gender":"female","birthDate":"2010-03-15","entryDate":"2020-09-01","exitDate":"2028-07-31","text":"t","classAssignments":[{"classId":5,"classExternKey":"K","className":"1A","startDate":"2025-09-01","endDate":"2026-07-31"}],"classAssignment":{"classId":5,"startDate":"2025-09-01"},"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"},"studentAttributes":{"Own Key":"v"}}
                """);
            var input = StudentInput.FromExisting(await api.Client.Students.GetAsync("1"));
            api.Server.Respond("""{"students":[]}""");

            await api.Client.Students.UpdateAsync(new[] { input });

            AssertJson(
                """
                {"students":[{"id":1,"lastName":"Bach","shortName":"BachA","externKey":"S1","nationalId":"N1","catalogNumber":3,"attestationRequirement":true,"attestationRequirementSince":"2025-09-02","compulsorySchooling":true,"adult":false,"active":true,"forename":"Anna","gender":"female","birthDate":"2010-03-15","entryDate":"2020-09-01","exitDate":"2028-07-31","text":"t","address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"},"studentAttributes":{"Own Key":"v"}}]}
                """, api.Server.LastCall.Body);
        }

        [Fact]
        public async Task Teacher_FromExisting_KeepsAllValues()
        {
            using var api = new PlatformFixture(
                """
                {"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"Ba","externKey":"T1","nationalId":"N1","forename":"Anna","title":"Dr.","personnelNumber":"P","text":"t","birthDate":"1980-03-15","gender":"inter","entryDate":"2020-09-01","exitDate":"2028-07-31","relevantForAccounting":true,"otherActivitiesPercentage":10,"active":true,"targetHoursPerWeek":[{"hours":22.5,"from":"2025-09-01","to":"2026-07-31"}],"room":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"departments":[{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"}],"teachingQualifications":[{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"}],"teacherStatus":[{"id":5,"externKey":"e5","shortName":"s5","longName":"l5","from":"2025-09-01","to":"2026-07-31"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}
                """);
            var input = TeacherInput.FromExisting(await api.Client.Teachers.GetAsync("1"));
            api.Server.Respond("""{"teachers":[]}""");

            await api.Client.Teachers.UpdateAsync(new[] { input });

            AssertJson(
                """
                {"teachers":[{"id":1,"lastName":"Bach","shortName":"Ba","externKey":"T1","nationalId":"N1","forename":"Anna","title":"Dr.","personnelNumber":"P","text":"t","birthDate":"1980-03-15","gender":"inter","entryDate":"2020-09-01","exitDate":"2028-07-31","relevantForAccounting":true,"otherActivitiesPercentage":10,"active":true,"targetHoursPerWeek":[{"hours":22.5,"from":"2025-09-01","to":"2026-07-31"}],"room":{"id":2},"departments":[{"id":3}],"teachingQualifications":[{"id":4}],"teacherStatus":[{"id":5,"from":"2025-09-01","to":"2026-07-31"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}]}
                """, api.Server.LastCall.Body);
        }

        [Fact]
        public async Task LegalGuardian_FromExisting_KeepsAllValues()
        {
            using var api = new PlatformFixture(
                """
                {"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachP","externKey":"G1","nationalId":"N1","forename":"Anna","degree":"d","grade":"g","postgrade":"p","students":[{"id":7,"externKey":"e","shortName":"s","nationalId":"n","longName":"l"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}
                """);
            var input = LegalGuardianInput.FromExisting(await api.Client.LegalGuardians.GetAsync("1"));
            api.Server.Respond("""{"legalGuardians":[]}""");

            await api.Client.LegalGuardians.UpdateAsync(new[] { input });

            AssertJson(
                """
                {"legalGuardians":[{"id":1,"lastName":"Bach","students":[{"id":7}],"shortName":"BachP","externKey":"G1","nationalId":"N1","forename":"Anna","degree":"d","grade":"g","postgrade":"p","address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}]}
                """, api.Server.LastCall.Body);
        }

        [Fact]
        public async Task Class_FromExisting_KeepsAllValues()
        {
            using var api = new PlatformFixture(
                """
                {"id":1,"dateLastModified":"2025-08-01T00:00:00Z","shortName":"1A","schoolyearId":20,"externKey":"C1","longName":"Class 1A","alternateName":"A","nameWinterSemester":"W","nameSummerSemester":"S","from":"2025-09-01","to":"2026-07-31","active":true,"text":"t","classLevel":1,"numberOfMaleStudents":12,"numberOfFemaleStudents":13,"absenceCheck":true,"teachingContent":true,"department":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"room":{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"},"classTeachers":[{"id":4,"externKey":"e","shortName":"s","surname":"Bach","firstname":"Anna"}]}
                """);
            var input = SchoolClassInput.FromExisting(await api.Client.Classes.GetAsync("1"));
            api.Server.Respond("""{"classes":[]}""");

            await api.Client.Classes.UpdateAsync(new[] { input });

            AssertJson(
                """
                {"classes":[{"id":1,"shortName":"1A","schoolyear":{"id":20},"externKey":"C1","longName":"Class 1A","alternateName":"A","nameWinterSemester":"W","nameSummerSemester":"S","from":"2025-09-01","to":"2026-07-31","active":true,"text":"t","classLevel":1,"numberOfMaleStudents":12,"numberOfFemaleStudents":13,"absenceCheck":true,"teachingContent":true,"department":{"id":2},"room":{"id":3},"classTeachers":[{"id":4}]}]}
                """, api.Server.LastCall.Body);
        }

        [Fact]
        public async Task User_FromExisting_KeepsAllValues()
        {
            using var api = new PlatformFixture(
                """
                {"externUuid":"uuid-1","externKey":"U1","name":"bach","dateLastModified":"2026-01-13T11:12:20.851Z","enabled":true,"accountLocked":true,"role":"legal_guardian","person":{"id":2,"externKey":"e","shortname":"s","fullname":"Anna Bach"},"userGroup":{"id":3,"name":"Parents"},"department":{"id":4,"externKey":"e","shortname":"s","longname":"l"},"languageCode":"deAT","email":"a@example.com","office365Id":"o"}
                """);
            var input = UserInput.FromExisting(await api.Client.Users.GetAsync("1"));
            api.Server.Respond("""{"users":[]}""");

            await api.Client.Users.UpdateAsync(new[] { input });

            AssertJson(
                """
                {"users":[{"externUuid":"uuid-1","name":"bach","role":"legal_guardian","languageCode":"deAT","externKey":"U1","enabled":true,"person":{"id":2},"userGroup":{"id":3},"department":{"id":4},"email":"a@example.com","office365Id":"o"}]}
                """, api.Server.LastCall.Body);
        }

        [Fact]
        public async Task Student_ClassAndAttributes_AreSent()
        {
            using var api = new PlatformFixture("""{"students":[]}""");

            await api.Client.Students.CreateAsync(new[]
            {
                Student with
                {
                    ClassAssignment = new StudentClassInput { ClassName = "1A", StartDate = new DateOnly(2025, 9, 1) },
                    StudentAttributes = new Dictionary<string, string> { ["Own Key"] = "v" }
                }
            });

            AssertJson("""{"students":[{"lastName":"Bach","shortName":"BachA","classAssignment":{"className":"1A","startDate":"2025-09-01"},"studentAttributes":{"Own Key":"v"}}]}""",
                api.Server.LastCall.Body);
        }

        [Fact]
        public async Task References_UseTheSpellingOfEachApi()
        {
            using var api = new PlatformFixture("""{"users":[],"teachers":[]}""");

            await api.Client.Users.CreateAsync(new[]
            {
                new UserInput
                {
                    Name = "a", Role = EUserRole.Teacher, LanguageCode = "de", Person = new() { Shortname = "Ba" }, UserGroup = new() { Name = "G" }
                }
            });
            Assert.Contains("\"person\":{\"shortname\":\"Ba\"},\"userGroup\":{\"name\":\"G\"}", api.Server.LastCall.Body);

            await api.Client.Teachers.CreateAsync(new[]
            {
                new TeacherInput
                {
                    LastName = "a", ShortName = "b", Room = Reference.ByShortName("R1"), Departments = new[] { Reference.ByExternKey("D") }
                }
            });
            Assert.Contains("\"room\":{\"shortName\":\"R1\"},\"departments\":[{\"externKey\":\"D\"}]", api.Server.LastCall.Body);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Users_SendPasswords(bool send)
        {
            using var api = new PlatformFixture("""{"users":[]}""");
            var users = new[] { new UserInput { Name = "a", Role = EUserRole.Staff, LanguageCode = "de" } };

            await api.Client.Users.CreateAsync(users, send);

            Assert.Equal(PlatformFixture.BaseUrl + "v1/users?sendpasswords=" + (send ? "true" : "false"), api.Server.LastCall.Url);
        }

        [Fact]
        public async Task Students_SchoolYear()
        {
            using var api = new PlatformFixture("""{"students":[{"id":1}]}""");
            api.Server.Respond("""{"students":[]}""").Respond("{}");

            await api.Client.Students.GetAllAsync(20, new ListQuery { Limit = 1 });
            Assert.Equal(new[] { 0, 1 }.Select(o => $"{PlatformFixture.BaseUrl}v3/students?limit=1&offset={o}&schoolyearId=20"), api.Server.Calls.Select(c => c.Url));

            await api.Client.Students.GetAsync("S 1", 20);
            Assert.Equal(PlatformFixture.BaseUrl + "v3/students/S%201?schoolyearId=20", api.Server.LastCall.Url);
        }

        [Fact]
        public async Task InvalidInput_IsRejectedBeforeSending()
        {
            await AssertRejectedAsync(c => c.Students.CreateAsync(null));
            await AssertRejectedAsync(c => c.Students.CreateAsync(Array.Empty<StudentInput>()));
            await AssertRejectedAsync(c => c.Students.CreateAsync(new StudentInput[] { null }));
            await AssertRejectedAsync(c => c.Students.CreateAsync(new[] { Student with { Id = 1 } }));
            await AssertRejectedAsync(c => c.Students.UpdateAsync(new[] { Student }));
            await AssertRejectedAsync(c => c.Students.UpdateAsync(new[] { Student with { Id = 1 }, Student }));
            await AssertRejectedAsync(c => c.Teachers.UpdateAsync(new[] { new TeacherInput { LastName = "a", ShortName = "b", ExternKey = " " } }));
            await AssertRejectedAsync(c => c.LegalGuardians.UpdateAsync(new[] { new LegalGuardianInput { LastName = "a", Students = Array.Empty<GuardianStudentInput>() } }));
            await AssertRejectedAsync(c => c.Classes.UpdateAsync(new[] { new SchoolClassInput { ShortName = "", Schoolyear = new() } }));
            await AssertRejectedAsync(c => c.Users.UpdateAsync(new[] { new UserInput { Name = "a", Role = EUserRole.Other, LanguageCode = "de" } }));
            await AssertRejectedAsync(c => c.Students.SetNationalIdsAsync(null));
            await AssertRejectedAsync(c => c.Students.SetNationalIdsAsync(new Dictionary<long, string>()));
        }

        [Fact]
        public async Task UnknownEnumValue_IsNotSent()
        {
            using var api = new PlatformFixture("""{"id":1,"gender":"new"}""");
            StudentInput input = StudentInput.FromExisting(await api.Client.Students.GetAsync("1"));
            Assert.Equal(EGender.Unknown, input.Gender);

            await AssertRejectedAsync(c => c.Students.UpdateAsync(new[] { input }));
        }

        [Fact]
        public void Texts_ContainNoPersonalData()
        {
            var address = new PersonAddress { Street = "Secret" };
            var account = new PersonAccount { Name = "Secret" };
            object[] inputs =
            {
                address, account, Student with { LastName = "Secret", Address = address, User = account },
                new TeacherInput { LastName = "Secret", ShortName = "Secret" },
                new LegalGuardianInput { LastName = "Secret", Students = Array.Empty<GuardianStudentInput>() },
                new UserInput { Name = "Secret", Role = EUserRole.Other, LanguageCode = "de" }
            };

            Assert.All(inputs, i => Assert.DoesNotContain("Secret", i.ToString()));
        }
    }
}
