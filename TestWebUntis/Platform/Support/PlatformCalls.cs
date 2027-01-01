using WebUntis.Platform;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Queries;
using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Tests.Platform.Support
{
    /// <summary>Every supported endpoint with its address, a complete response and the method that calls it.</summary>
    public sealed record PlatformCall(string Name, string Url, string Response, Func<IPlatformClient, CancellationToken, Task<object>> Invoke)
    {
        /// <summary>HTTP method.</summary>
        public string Method { get; init; } = "GET";

        /// <summary>Expected content of the request, or null if the call is not tested here.</summary>
        public string Body { get; init; }

        /// <summary>Writing calls must never be repeated.</summary>
        public bool IsWriting => Method != "GET";
    }

    public static class PlatformCalls
    {
        private static async Task<object> Box<T>(Task<T> task) => await task;

        private static readonly PlatformCall[] Calls =
        {
            new("teacher absences", "v1/teacher-absence",
                """
                {"absences":[{"id":1,"externKey":"A","dateLastModified":"2026-02-01T00:00:00Z","start":"2026-02-21T08:00:00","end":"2026-02-22T12:00:00","teacherId":2,"reasonId":3,"deleted":true,"note":"n"}]}
                """,
                (c, ct) => Box(c.TeacherAbsences.GetAllAsync(ct: ct))),
            new("teacher absence", "v1/teacher-absence/42",
                """
                {"id":1,"externKey":"A","dateLastModified":"2026-02-01T00:00:00Z","start":"2026-02-21T08:00:00","end":"2026-02-22T12:00:00","teacherId":2,"reasonId":3,"deleted":true,"note":"n"}
                """,
                (c, ct) => Box(c.TeacherAbsences.GetAsync(42, ct))),
            new("teacher absence create", "v1/teacher-absence",
                """
                {"id":1,"externKey":"A","dateLastModified":"2026-02-01T00:00:00Z","start":"2026-02-21T08:00:00","end":"2026-02-22T12:00:00","teacherId":2,"reasonId":3,"deleted":true,"note":"n"}
                """,
                (c, ct) => Box(c.TeacherAbsences.CreateAsync(2, new TeacherAbsenceInput { Start = new DateTime(2026, 2, 21, 8, 0, 0), End = new DateTime(2026, 2, 22, 12, 0, 0) }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"teacherId":2,"start":"2026-02-21T08:00:00","end":"2026-02-22T12:00:00"}
                        """
                },
            new("teacher absence update", "v1/teacher-absence/42",
                """
                {"id":1,"externKey":"A","dateLastModified":"2026-02-01T00:00:00Z","start":"2026-02-21T08:00:00","end":"2026-02-22T12:00:00","teacherId":2,"reasonId":3,"deleted":true,"note":"n"}
                """,
                (c, ct) => Box(c.TeacherAbsences.UpdateAsync(42, new TeacherAbsenceInput { Start = new DateTime(2026, 2, 21, 8, 0, 0), End = new DateTime(2026, 2, 22, 12, 0, 0), ReasonId = 3, Note = "n" }, ct)))
                {
                    Method = "PUT",
                    Body =
                        """
                        {"start":"2026-02-21T08:00:00","end":"2026-02-22T12:00:00","reasonId":3,"note":"n"}
                        """
                },
            new("teacher absence delete", "v1/teacher-absence/42",
                """
                {"id":1,"externKey":"A","dateLastModified":"2026-02-01T00:00:00Z","start":"2026-02-21T08:00:00","end":"2026-02-22T12:00:00","teacherId":2,"reasonId":3,"deleted":true,"note":"n"}
                """,
                (c, ct) => Box(c.TeacherAbsences.DeleteAsync(42, ct))) { Method = "DELETE" },
            new("events", "v1/timetable/events",
                """
                true
                """,
                (c, ct) => Box(c.CalendarEvents.ApplyAsync(new CalendarEventChanges { Delete = new[] { "e1" } }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"events_delete":["e1"]}
                        """
                },
            new("events delete all", "v1/timetable/events",
                """
                true
                """,
                (c, ct) => Box(c.CalendarEvents.DeleteAllAsync(ct))) { Method = "DELETE" },
            new("message", "v1/messages",
                """
                {"data":{"numberOfRecipients":5},"error":{"message":"Validation Failed","details":["a","b"]}}
                """,
                (c, ct) => Box(c.Messages.SendAsync(new MessageInput { Subject = "s", RecipientUserUuids = new[] { "u1" } }, ct))) { Method = "POST" },
            new("notification", "v1/notifications",
                """
                {"externalId":"n1","correlationId":"c1","status":"PARTIALLY_ACCEPTED","recipientFailures":[{"userUuid":"u2","reason":"NOT_ACTIVE"}],"acceptedAt":"2026-10-22T15:34:25.951Z"}
                """,
                (c, ct) => Box(c.Notifications.SendAsync(new NotificationInput { ExternalId = "n1", Category = "news", Subject = "s", Body = "b", RecipientUserUuids = new[] { "u1", "u2", "U1" } }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"externalId":"n1","category":"news","subject":"s","body":"b","recipientUserUuids":["u1","u2"]}
                        """
                },
            new("emergency notification", "v1/emergency-notifications",
                """
                {"externalId":"n1","correlationId":"c1","status":"PARTIALLY_ACCEPTED","recipientFailures":[{"userUuid":"u2","reason":"NOT_ACTIVE"}],"acceptedAt":"2026-10-22T15:34:25.951Z"}
                """,
                (c, ct) => Box(c.Notifications.SendEmergencyAsync(new NotificationInput { ExternalId = "n1", Category = "news", Subject = "s", Body = "b", RecipientUserUuids = new[] { "u1", "u2", "U1" } }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"externalId":"n1","category":"news","subject":"s","body":"b","recipientUserUuids":["u1","u2"]}
                        """
                },
            new("students", "v3/students?limit=100&offset=0",
                """
                {"students":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachA","externKey":"S1","nationalId":"N1","catalogNumber":3,"attestationRequirement":true,"attestationRequirementSince":"2025-09-02","compulsorySchooling":true,"adult":false,"active":true,"forename":"Anna","gender":"female","birthDate":"2010-03-15","entryDate":"2020-09-01","exitDate":"2028-07-31","text":"t","classAssignments":[{"classId":5,"classExternKey":"K","className":"1A","startDate":"2025-09-01","endDate":"2026-07-31"}],"classAssignment":{"classId":5,"startDate":"2025-09-01"},"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"},"studentAttributes":{"Own Key":"v"}}]}
                """,
                (c, ct) => Box(c.Students.GetAllAsync(ct: ct))),
            new("students single", "v3/students/a%2F1",
                """
                {"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachA","externKey":"S1","nationalId":"N1","catalogNumber":3,"attestationRequirement":true,"attestationRequirementSince":"2025-09-02","compulsorySchooling":true,"adult":false,"active":true,"forename":"Anna","gender":"female","birthDate":"2010-03-15","entryDate":"2020-09-01","exitDate":"2028-07-31","text":"t","classAssignments":[{"classId":5,"classExternKey":"K","className":"1A","startDate":"2025-09-01","endDate":"2026-07-31"}],"classAssignment":{"classId":5,"startDate":"2025-09-01"},"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"},"studentAttributes":{"Own Key":"v"}}
                """,
                (c, ct) => Box(c.Students.GetAsync("a/1", ct))),
            new("students create", "v3/students",
                """
                {"students":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachA","externKey":"S1","nationalId":"N1","catalogNumber":3,"attestationRequirement":true,"attestationRequirementSince":"2025-09-02","compulsorySchooling":true,"adult":false,"active":true,"forename":"Anna","gender":"female","birthDate":"2010-03-15","entryDate":"2020-09-01","exitDate":"2028-07-31","text":"t","classAssignments":[{"classId":5,"classExternKey":"K","className":"1A","startDate":"2025-09-01","endDate":"2026-07-31"}],"classAssignment":{"classId":5,"startDate":"2025-09-01"},"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"},"studentAttributes":{"Own Key":"v"}}]}
                """,
                (c, ct) => Box(c.Students.CreateAsync(new[] { new StudentInput { LastName = "Bach", ShortName = "BachA" } }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"students":[{"lastName":"Bach","shortName":"BachA"}]}
                        """
                },
            new("students update", "v3/students",
                """
                {"students":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachA","externKey":"S1","nationalId":"N1","catalogNumber":3,"attestationRequirement":true,"attestationRequirementSince":"2025-09-02","compulsorySchooling":true,"adult":false,"active":true,"forename":"Anna","gender":"female","birthDate":"2010-03-15","entryDate":"2020-09-01","exitDate":"2028-07-31","text":"t","classAssignments":[{"classId":5,"classExternKey":"K","className":"1A","startDate":"2025-09-01","endDate":"2026-07-31"}],"classAssignment":{"classId":5,"startDate":"2025-09-01"},"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"},"studentAttributes":{"Own Key":"v"}}]}
                """,
                (c, ct) => Box(c.Students.UpdateAsync(new[] { new StudentInput { Id = 1, LastName = "Bach", ShortName = "BachA" } }, ct)))
                {
                    Method = "PUT",
                    Body =
                        """
                        {"students":[{"id":1,"lastName":"Bach","shortName":"BachA"}]}
                        """
                },
            new("students national ids", "v3/students",
                """
                true
                """,
                (c, ct) => Box(c.Students.SetNationalIdsAsync(new Dictionary<long, string> { [1] = "N", [2] = null }, ct)))
                {
                    Method = "PATCH",
                    Body =
                        """
                        {"students":[{"id":1,"nationalId":"N"},{"id":2,"nationalId":""}]}
                        """
                },
            new("teachers", "v2/teachers?limit=100&offset=0",
                """
                {"teachers":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"Ba","externKey":"T1","nationalId":"N1","forename":"Anna","title":"Dr.","personnelNumber":"P","text":"t","birthDate":"1980-03-15","gender":"inter","entryDate":"2020-09-01","exitDate":"2028-07-31","relevantForAccounting":true,"otherActivitiesPercentage":10,"active":true,"targetHoursPerWeek":[{"hours":22.5,"from":"2025-09-01","to":"2026-07-31"}],"room":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"departments":[{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"}],"teachingQualifications":[{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"}],"teacherStatus":[{"id":5,"externKey":"e5","shortName":"s5","longName":"l5","from":"2025-09-01","to":"2026-07-31"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}]}
                """,
                (c, ct) => Box(c.Teachers.GetAllAsync(ct: ct))),
            new("teachers single", "v2/teachers/a%2F1",
                """
                {"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"Ba","externKey":"T1","nationalId":"N1","forename":"Anna","title":"Dr.","personnelNumber":"P","text":"t","birthDate":"1980-03-15","gender":"inter","entryDate":"2020-09-01","exitDate":"2028-07-31","relevantForAccounting":true,"otherActivitiesPercentage":10,"active":true,"targetHoursPerWeek":[{"hours":22.5,"from":"2025-09-01","to":"2026-07-31"}],"room":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"departments":[{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"}],"teachingQualifications":[{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"}],"teacherStatus":[{"id":5,"externKey":"e5","shortName":"s5","longName":"l5","from":"2025-09-01","to":"2026-07-31"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}
                """,
                (c, ct) => Box(c.Teachers.GetAsync("a/1", ct))),
            new("teachers create", "v2/teachers",
                """
                {"teachers":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"Ba","externKey":"T1","nationalId":"N1","forename":"Anna","title":"Dr.","personnelNumber":"P","text":"t","birthDate":"1980-03-15","gender":"inter","entryDate":"2020-09-01","exitDate":"2028-07-31","relevantForAccounting":true,"otherActivitiesPercentage":10,"active":true,"targetHoursPerWeek":[{"hours":22.5,"from":"2025-09-01","to":"2026-07-31"}],"room":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"departments":[{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"}],"teachingQualifications":[{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"}],"teacherStatus":[{"id":5,"externKey":"e5","shortName":"s5","longName":"l5","from":"2025-09-01","to":"2026-07-31"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}]}
                """,
                (c, ct) => Box(c.Teachers.CreateAsync(new[] { new TeacherInput { LastName = "Bach", ShortName = "Ba" } }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"teachers":[{"lastName":"Bach","shortName":"Ba"}]}
                        """
                },
            new("teachers update", "v2/teachers",
                """
                {"teachers":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"Ba","externKey":"T1","nationalId":"N1","forename":"Anna","title":"Dr.","personnelNumber":"P","text":"t","birthDate":"1980-03-15","gender":"inter","entryDate":"2020-09-01","exitDate":"2028-07-31","relevantForAccounting":true,"otherActivitiesPercentage":10,"active":true,"targetHoursPerWeek":[{"hours":22.5,"from":"2025-09-01","to":"2026-07-31"}],"room":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"departments":[{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"}],"teachingQualifications":[{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"}],"teacherStatus":[{"id":5,"externKey":"e5","shortName":"s5","longName":"l5","from":"2025-09-01","to":"2026-07-31"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}]}
                """,
                (c, ct) => Box(c.Teachers.UpdateAsync(new[] { new TeacherInput { LastName = "Bach", ShortName = "Ba", NationalId = "N" } }, ct)))
                {
                    Method = "PUT",
                    Body =
                        """
                        {"teachers":[{"lastName":"Bach","shortName":"Ba","nationalId":"N"}]}
                        """
                },
            new("teachers national ids", "v2/teachers",
                """
                true
                """,
                (c, ct) => Box(c.Teachers.SetNationalIdsAsync(new Dictionary<long, string> { [1] = "N", [2] = null }, ct)))
                {
                    Method = "PATCH",
                    Body =
                        """
                        {"teachers":[{"id":1,"nationalId":"N"},{"id":2,"nationalId":""}]}
                        """
                },
            new("legalGuardians", "v1/legal-guardians?limit=100&offset=0",
                """
                {"legalGuardians":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachP","externKey":"G1","nationalId":"N1","forename":"Anna","degree":"d","grade":"g","postgrade":"p","students":[{"id":7,"externKey":"e","shortName":"s","nationalId":"n","longName":"l"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}]}
                """,
                (c, ct) => Box(c.LegalGuardians.GetAllAsync(ct: ct))),
            new("legalGuardians single", "v1/legal-guardians/a%2F1",
                """
                {"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachP","externKey":"G1","nationalId":"N1","forename":"Anna","degree":"d","grade":"g","postgrade":"p","students":[{"id":7,"externKey":"e","shortName":"s","nationalId":"n","longName":"l"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}
                """,
                (c, ct) => Box(c.LegalGuardians.GetAsync("a/1", ct))),
            new("legalGuardians create", "v1/legal-guardians",
                """
                {"legalGuardians":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachP","externKey":"G1","nationalId":"N1","forename":"Anna","degree":"d","grade":"g","postgrade":"p","students":[{"id":7,"externKey":"e","shortName":"s","nationalId":"n","longName":"l"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}]}
                """,
                (c, ct) => Box(c.LegalGuardians.CreateAsync(new[] { new LegalGuardianInput { LastName = "Bach", Students = new[] { new GuardianStudentInput { NationalId = "N" } } } }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"legalGuardians":[{"lastName":"Bach","students":[{"nationalId":"N"}]}]}
                        """
                },
            new("legalGuardians update", "v1/legal-guardians",
                """
                {"legalGuardians":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","lastName":"Bach","shortName":"BachP","externKey":"G1","nationalId":"N1","forename":"Anna","degree":"d","grade":"g","postgrade":"p","students":[{"id":7,"externKey":"e","shortName":"s","nationalId":"n","longName":"l"}],"address":{"street":"S","city":"C","postCode":"1","country":"DE","email":"a@example.com","phone":"2","mobile":"3","fax":"4"},"user":{"id":9,"dateLastModified":"2025-08-01T00:00:00Z","name":"bach","externKey":"u9","languageCode":"de","email":"b@example.com","office365Id":"o","enabled":false,"externUuid":"uuid-9"}}]}
                """,
                (c, ct) => Box(c.LegalGuardians.UpdateAsync(new[] { new LegalGuardianInput { ExternKey = "G", LastName = "Bach", Students = Array.Empty<GuardianStudentInput>() } }, ct)))
                {
                    Method = "PUT",
                    Body =
                        """
                        {"legalGuardians":[{"lastName":"Bach","students":[],"externKey":"G"}]}
                        """
                },
            new("legalGuardians national ids", "v1/legal-guardians",
                """
                true
                """,
                (c, ct) => Box(c.LegalGuardians.SetNationalIdsAsync(new Dictionary<long, string> { [1] = "N", [2] = null }, ct)))
                {
                    Method = "PATCH",
                    Body =
                        """
                        {"legalGuardians":[{"id":1,"nationalId":"N"},{"id":2,"nationalId":""}]}
                        """
                },
            new("classes", "v2/classes?limit=100&offset=0",
                """
                {"classes":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","shortName":"1A","schoolyearId":20,"externKey":"C1","longName":"Class 1A","alternateName":"A","nameWinterSemester":"W","nameSummerSemester":"S","from":"2025-09-01","to":"2026-07-31","active":true,"text":"t","classLevel":1,"numberOfMaleStudents":12,"numberOfFemaleStudents":13,"absenceCheck":true,"teachingContent":true,"department":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"room":{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"},"classTeachers":[{"id":4,"externKey":"e","shortName":"s","surname":"Bach","firstname":"Anna"}]}]}
                """,
                (c, ct) => Box(c.Classes.GetAllAsync(ct: ct))),
            new("classes single", "v2/classes/a%2F1",
                """
                {"id":1,"dateLastModified":"2025-08-01T00:00:00Z","shortName":"1A","schoolyearId":20,"externKey":"C1","longName":"Class 1A","alternateName":"A","nameWinterSemester":"W","nameSummerSemester":"S","from":"2025-09-01","to":"2026-07-31","active":true,"text":"t","classLevel":1,"numberOfMaleStudents":12,"numberOfFemaleStudents":13,"absenceCheck":true,"teachingContent":true,"department":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"room":{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"},"classTeachers":[{"id":4,"externKey":"e","shortName":"s","surname":"Bach","firstname":"Anna"}]}
                """,
                (c, ct) => Box(c.Classes.GetAsync("a/1", ct))),
            new("classes create", "v2/classes",
                """
                {"classes":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","shortName":"1A","schoolyearId":20,"externKey":"C1","longName":"Class 1A","alternateName":"A","nameWinterSemester":"W","nameSummerSemester":"S","from":"2025-09-01","to":"2026-07-31","active":true,"text":"t","classLevel":1,"numberOfMaleStudents":12,"numberOfFemaleStudents":13,"absenceCheck":true,"teachingContent":true,"department":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"room":{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"},"classTeachers":[{"id":4,"externKey":"e","shortName":"s","surname":"Bach","firstname":"Anna"}]}]}
                """,
                (c, ct) => Box(c.Classes.CreateAsync(new[] { new SchoolClassInput { ShortName = "1A", Schoolyear = new() { ReferenceDate = new DateOnly(2025, 9, 1) } } }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"classes":[{"shortName":"1A","schoolyear":{"referenceDate":"2025-09-01"}}]}
                        """
                },
            new("classes update", "v2/classes",
                """
                {"classes":[{"id":1,"dateLastModified":"2025-08-01T00:00:00Z","shortName":"1A","schoolyearId":20,"externKey":"C1","longName":"Class 1A","alternateName":"A","nameWinterSemester":"W","nameSummerSemester":"S","from":"2025-09-01","to":"2026-07-31","active":true,"text":"t","classLevel":1,"numberOfMaleStudents":12,"numberOfFemaleStudents":13,"absenceCheck":true,"teachingContent":true,"department":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"room":{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"},"classTeachers":[{"id":4,"externKey":"e","shortName":"s","surname":"Bach","firstname":"Anna"}]}]}
                """,
                (c, ct) => Box(c.Classes.UpdateAsync(new[] { new SchoolClassInput { ShortName = "1A", Schoolyear = new() { Id = 2 } } }, ct)))
                {
                    Method = "PUT",
                    Body =
                        """
                        {"classes":[{"shortName":"1A","schoolyear":{"id":2}}]}
                        """
                },
            new("users", "v1/users?limit=100&offset=0",
                """
                {"users":[{"externUuid":"uuid-1","externKey":"U1","name":"bach","dateLastModified":"2026-01-13T11:12:20.851Z","enabled":true,"accountLocked":true,"role":"legal_guardian","person":{"id":2,"externKey":"e","shortname":"s","fullname":"Anna Bach"},"userGroup":{"id":3,"name":"Parents"},"department":{"id":4,"externKey":"e","shortname":"s","longname":"l"},"languageCode":"deAT","email":"a@example.com","office365Id":"o"}]}
                """,
                (c, ct) => Box(c.Users.GetAllAsync(ct: ct))),
            new("users single", "v1/users/a%2F1",
                """
                {"externUuid":"uuid-1","externKey":"U1","name":"bach","dateLastModified":"2026-01-13T11:12:20.851Z","enabled":true,"accountLocked":true,"role":"legal_guardian","person":{"id":2,"externKey":"e","shortname":"s","fullname":"Anna Bach"},"userGroup":{"id":3,"name":"Parents"},"department":{"id":4,"externKey":"e","shortname":"s","longname":"l"},"languageCode":"deAT","email":"a@example.com","office365Id":"o"}
                """,
                (c, ct) => Box(c.Users.GetAsync("a/1", ct))),
            new("users create", "v1/users",
                """
                {"users":[{"externUuid":"uuid-1","externKey":"U1","name":"bach","dateLastModified":"2026-01-13T11:12:20.851Z","enabled":true,"accountLocked":true,"role":"legal_guardian","person":{"id":2,"externKey":"e","shortname":"s","fullname":"Anna Bach"},"userGroup":{"id":3,"name":"Parents"},"department":{"id":4,"externKey":"e","shortname":"s","longname":"l"},"languageCode":"deAT","email":"a@example.com","office365Id":"o"}]}
                """,
                (c, ct) => Box(c.Users.CreateAsync(new[] { new UserInput { Name = "bach", Role = EUserRole.ApprenticeRepresentative, LanguageCode = "de" } }, ct)))
                {
                    Method = "POST",
                    Body =
                        """
                        {"users":[{"name":"bach","role":"apprentice_representative","languageCode":"de"}]}
                        """
                },
            new("users update", "v1/users",
                """
                {"users":[{"externUuid":"uuid-1","externKey":"U1","name":"bach","dateLastModified":"2026-01-13T11:12:20.851Z","enabled":true,"accountLocked":true,"role":"legal_guardian","person":{"id":2,"externKey":"e","shortname":"s","fullname":"Anna Bach"},"userGroup":{"id":3,"name":"Parents"},"department":{"id":4,"externKey":"e","shortname":"s","longname":"l"},"languageCode":"deAT","email":"a@example.com","office365Id":"o"}]}
                """,
                (c, ct) => Box(c.Users.UpdateAsync(new[] { new UserInput { ExternUuid = "u", Name = "bach", Role = EUserRole.Admin, LanguageCode = "de" } }, ct)))
                {
                    Method = "PUT",
                    Body =
                        """
                        {"users":[{"externUuid":"u","name":"bach","role":"admin","languageCode":"de"}]}
                        """
                },
            new("rooms", "v1/rooms?limit=100&offset=0",
                """
                {"rooms":[{"id":1,"externKey":"R1","dateLastModified":"2025-12-17T10:12:30.851Z","shortname":"R1","longName":"Room 1","alternateName":"A","active":true,"text":"t","capacity":30,"capacityForExams":15,"area":60,"bookNoLaterThan":3600,"bookingPossible":true,"reservationsOnly":true,"supervisionArea":true,"personInChargeUser":{"id":2,"externKey":"P","UUID":"8a0c","username":"bach","fullName":"Anna Bach"},"building":{"id":3,"shortName":"B","longname":"Building"},"department":{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"},"roomType":{"id":5,"shortName":"T","longname":"Type"},"resources":[{"id":6,"externKey":"e6","shortName":"s6","longName":"l6"}],"roomGroups":[{"id":7,"externKey":"e7","shortName":"s7","longName":"l7"}]}]}
                """,
                (c, ct) => Box(c.Rooms.GetAllAsync(ct: ct))),
            new("room", "v1/rooms/R%201",
                """
                {"id":1,"externKey":"R1","dateLastModified":"2025-12-17T10:12:30.851Z","shortname":"R1","longName":"Room 1","alternateName":"A","active":true,"text":"t","capacity":30,"capacityForExams":15,"area":60,"bookNoLaterThan":3600,"bookingPossible":true,"reservationsOnly":true,"supervisionArea":true,"personInChargeUser":{"id":2,"externKey":"P","UUID":"8a0c","username":"bach","fullName":"Anna Bach"},"building":{"id":3,"shortName":"B","longname":"Building"},"department":{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"},"roomType":{"id":5,"shortName":"T","longname":"Type"},"resources":[{"id":6,"externKey":"e6","shortName":"s6","longName":"l6"}],"roomGroups":[{"id":7,"externKey":"e7","shortName":"s7","longName":"l7"}]}
                """,
                (c, ct) => Box(c.Rooms.GetAsync("R 1", ct))),
            new("subjects", "v1/subjects?limit=100&offset=0",
                """
                {"subjects":[{"id":1,"externKey":"M","dateLastModified":"2025-12-17T10:12:30Z","shortname":"M","longName":"Maths","alternateName":"A","active":true,"text":"t","absenceCheck":true,"teachingContentIsCompulsory":true,"codes":"X","subjectType":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"teachingQualifications":[{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"}],"departments":[{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"}],"subjectGroups":[{"id":5,"externKey":"e5","shortName":"s5","longName":"l5"}]}]}
                """,
                (c, ct) => Box(c.Subjects.GetAllAsync(ct: ct))),
            new("subject", "v1/subjects/M%2F1",
                """
                {"id":1,"externKey":"M","dateLastModified":"2025-12-17T10:12:30Z","shortname":"M","longName":"Maths","alternateName":"A","active":true,"text":"t","absenceCheck":true,"teachingContentIsCompulsory":true,"codes":"X","subjectType":{"id":2,"externKey":"e2","shortName":"s2","longName":"l2"},"teachingQualifications":[{"id":3,"externKey":"e3","shortName":"s3","longName":"l3"}],"departments":[{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"}],"subjectGroups":[{"id":5,"externKey":"e5","shortName":"s5","longName":"l5"}]}
                """,
                (c, ct) => Box(c.Subjects.GetAsync("M/1", ct))),
            new("timetable", "v3/timetable?start=2025-09-01T00%3A00%3A00&end=2025-09-02T00%3A00%3A00&class=1",
                """
                {"version":"1.12.0","headerData":{"created":"2025-09-01T07:45:00","user":"app","school":{"tenantId":"1","name":"School"},"schoolYearStart":"2025-09-01","schoolYearEnd":"2026-06-30","filter":{"start":"2025-09-01T00:00:00","end":"2025-09-02T00:00:00","limit":10,"offset":1,"filterByChanges":{"dateLastModifiedAfter":"2025-08-01T00:00:00Z","dateLastModifiedUntil":"2025-08-02T00:00:00Z"},"filterByResource":[{"resourceType":"CLASS","id":1,"externKey":"1A"}]}},"masterData":{"classes":[{"id":1,"externKey":"e1","displayName":"d1"}],"departments":[{"id":2,"externKey":"e2","displayName":"d2"}],"rooms":[{"id":3,"externKey":"e3","displayName":"d3"}],"studentGroups":[{"id":4,"externKey":"e4","displayName":"d4"}],"students":[{"id":5,"externKey":"e5","displayName":"d5"}],"subjects":[{"id":6,"externKey":"e6","displayName":"d6","color":"#FF0000"}],"teachers":[{"id":7,"externKey":"e7","displayName":"d7"},{"id":8,"externKey":"e8","displayName":"d8"}]},"timetableData":{"timeGrids":[{"id":1,"timeGridSlots":[{"day":1,"unitOfDay":1,"start":755,"end":840,"name":"First"}]}],"periods":[{"id":100,"lessonId":10,"lessonExternKey":"L","lessonText":"t","lessonInfo":"i","notesAll":"n","substitutionText":"s","modified":"2025-08-31T10:00:00","start":"2025-09-01T07:55:00","end":"2025-09-01T08:40:00","type":"NORMAL_TEACHING_PERIOD","status":"CHANGED","relatedPeriod":1,"sourcePeriod":2,"destinationPeriod":3,"initialPeriod":4,"icons":["ONLINE"],"timegridId":1,"unitOfDay":"1","exam":{"id":9,"type":"Test","name":"Exam","teachers":[{"id":7,"status":"REGULAR"}],"studentgroup":{"id":4,"status":"REGULAR"},"students":[{"id":5,"status":"REGULAR"}]},"departments":[{"id":2,"status":"REGULAR"}],"classes":[{"id":1,"status":"REGULAR"}],"studentgroups":[{"id":4,"status":"REGULAR"}],"students":[{"id":5,"status":"REGULAR"}],"subjects":[{"id":6,"status":"REGULAR"}],"rooms":[{"id":3,"status":"REGULAR"}],"teachers":[{"id":7,"status":"REMOVED"},{"id":8,"status":"ADDED"}]}]}}
                """,
                (c, ct) => Box(c.Timetable.GetAsync(new TimetableQuery { Start = new DateTime(2025, 9, 1), End = new DateTime(2025, 9, 2), Classes = new long[] { 1 } }, ct))),
            new("periods", "v3/timetable/period?period=1&period=2",
                """
                {"version":"1.12.0","headerData":{"created":"2025-09-01T07:45:00","user":"app","school":{"tenantId":"1","name":"School"},"schoolYearStart":"2025-09-01","schoolYearEnd":"2026-06-30","filter":{"start":"2025-09-01T00:00:00","end":"2025-09-02T00:00:00","limit":10,"offset":1,"filterByChanges":{"dateLastModifiedAfter":"2025-08-01T00:00:00Z","dateLastModifiedUntil":"2025-08-02T00:00:00Z"},"filterByResource":[{"resourceType":"CLASS","id":1,"externKey":"1A"}]}},"masterData":{"classes":[{"id":1,"externKey":"e1","displayName":"d1"}],"departments":[{"id":2,"externKey":"e2","displayName":"d2"}],"rooms":[{"id":3,"externKey":"e3","displayName":"d3"}],"studentGroups":[{"id":4,"externKey":"e4","displayName":"d4"}],"students":[{"id":5,"externKey":"e5","displayName":"d5"}],"subjects":[{"id":6,"externKey":"e6","displayName":"d6","color":"#FF0000"}],"teachers":[{"id":7,"externKey":"e7","displayName":"d7"},{"id":8,"externKey":"e8","displayName":"d8"}]},"timetableData":{"timeGrids":[{"id":1,"timeGridSlots":[{"day":1,"unitOfDay":1,"start":755,"end":840,"name":"First"}]}],"periods":[{"id":100,"lessonId":10,"lessonExternKey":"L","lessonText":"t","lessonInfo":"i","notesAll":"n","substitutionText":"s","modified":"2025-08-31T10:00:00","start":"2025-09-01T07:55:00","end":"2025-09-01T08:40:00","type":"NORMAL_TEACHING_PERIOD","status":"CHANGED","relatedPeriod":1,"sourcePeriod":2,"destinationPeriod":3,"initialPeriod":4,"icons":["ONLINE"],"timegridId":1,"unitOfDay":"1","exam":{"id":9,"type":"Test","name":"Exam","teachers":[{"id":7,"status":"REGULAR"}],"studentgroup":{"id":4,"status":"REGULAR"},"students":[{"id":5,"status":"REGULAR"}]},"departments":[{"id":2,"status":"REGULAR"}],"classes":[{"id":1,"status":"REGULAR"}],"studentgroups":[{"id":4,"status":"REGULAR"}],"students":[{"id":5,"status":"REGULAR"}],"subjects":[{"id":6,"status":"REGULAR"}],"rooms":[{"id":3,"status":"REGULAR"}],"teachers":[{"id":7,"status":"REMOVED"},{"id":8,"status":"ADDED"}]}]}}
                """,
                (c, ct) => Box(c.Timetable.GetPeriodsAsync(new long[] { 1, 2, 1 }, ct: ct))),
            new("deleted periods", "v3/timetable/deleted-periods?dateLastModifiedAfter=2025-08-31T22%3A00%3A00",
                """
                [1,2]
                """,
                (c, ct) => Box(c.Timetable.GetDeletedPeriodsAsync(new DateTimeOffset(2025, 9, 1, 0, 0, 0, TimeSpan.FromHours(2)), ct))),
            new("exams", "v1/exam?start=2025-09-01&end=2025-09-30",
                """
                {"exams":[{"id":1,"lesson":{"id":2,"externalId":"e2"},"start":"2025-09-01T08:00:00","end":"2025-09-01T09:00:00","dateLastModified":"2025-08-01T00:00:00Z","status":"CANCELLED","examType":3,"examName":"n","examText":"t","teachers":[{"id":4,"externalId":"e4"}],"invigilators":[{"id":5,"externalId":"e5"}],"students":[{"id":6,"externalId":"e6"}]}]}
                """,
                (c, ct) => Box(c.Exams.GetAllAsync(new DateOnly(2025, 9, 1), new DateOnly(2025, 9, 30), ct: ct))),
            new("exam types", "v1/exam-types",
                """
                {"examTypes":[{"id":1,"externalId":"e","dateLastModified":"2025-08-01T00:00:00Z","name":"T","longName":"Test","inWriting":true}]}
                """,
                (c, ct) => Box(c.Exams.GetTypesAsync(ct: ct))),
            new("lessons", "v1/lesson?start=2025-09-01&id=1&id=2",
                """
                {"lessons":[{"id":1,"lessonNo":2,"lectureId":3,"start":"2025-09-01","end":"2026-06-30","displayName":"1a Math","dateLastModified":"2025-08-01T00:00:00Z","classes":[{"id":4,"externKey":"e4","shortName":"s4","longName":"l4"}],"subjects":[{"id":5,"externKey":"e5","shortName":"s5","longName":"l5"}],"teachers":[{"id":6,"externKey":"e6","shortName":"s6","firstName":"f6","lastName":"l6"}],"students":[{"id":7,"externKey":"e7","shortName":"s7","firstName":"f7","lastName":"l7","assignments":[{"start":"2025-09-01","end":"2026-01-31"}]}],"studentgroups":[{"id":8,"externKey":"e8","shortName":"s8","longName":"l8"}],"periodsPerWeek":4}]}
                """,
                (c, ct) => Box(c.Lessons.GetAllAsync(new DateOnly(2025, 9, 1), lessonIds: new long[] { 1, 2 }, ct: ct))),
            new("absences", "v1/classreg/students/absences",
                """
                {"studentAbsences":[{"studentId":1,"start":"2025-09-01T08:00:00","end":"2025-09-01T12:00:00","interruptions":[{"start":"2025-09-01T10:00:00","end":"2025-09-01T11:00:00"}]}]}
                """,
                (c, ct) => Box(c.StudentAbsences.GetAsync(new long[] { 1, 2 }, new DateTime(2025, 9, 1), new DateTime(2025, 9, 2), ct))),
            new("absence report", "v1/classreg/students/absencetimes?start=2025-09-01T00%3A00%3A00&end=2025-09-02T00%3A00%3A00&className=1A",
                """
                {"settings":{"missedPeriodCountsFrom":{"value":50,"unit":"percent"},"dayOfAbsenceCountsFrom":{"value":240,"unit":"minutes"}},"students":[{"studentId":1,"studentExternKey":"S1","totals":{"days":{"count":1,"remainingHours":2},"hours":3,"delays":4},"excusedTotals":{"days":{"count":10,"remainingHours":11},"hours":12,"delays":13},"unexcusedTotals":{"days":{"count":20,"remainingHours":21},"hours":22,"delays":23},"absenceTimes":[{"start":"2025-09-01T07:45:00","end":"2025-09-01T08:30:00","minutes":45,"subjectName":"M","status":"excused","type":"DELAY"}]}]}
                """,
                (c, ct) => Box(c.StudentAbsences.GetReportByClassAsync("1A", new DateTime(2025, 9, 1), new DateTime(2025, 9, 2), ct: ct))),
            new("lesson report", "v1/classreg/students/lessonabsences?studentId=1&lessonId=2&countingOnly=true",
                """
                {"start":"2025-09-01T00:00:00","end":"2026-06-30T23:59:59","countingOnly":true,"lessons":[{"lessonId":1,"subjectId":2,"subjectName":"M","periodsTotal":{"count":30,"minutes":1350}}],"students":[{"studentId":3,"lessons":[{"lessonId":1,"absentPeriodsTotal":{"count":4,"minutes":180},"excusedPeriodsTotal":{"count":3,"minutes":135}}]}]}
                """,
                (c, ct) => Box(c.StudentAbsences.GetLessonReportAsync(1, 2, countingOnly: true, ct: ct))),
            new("reasons", "v1/teacher-absence-reason?includeDeleted=true",
                """
                {"absences":[{"id":1,"isDeleted":true,"name":"K","longname":"Ill","countAbsence":true,"isMaternityLeave":true,"isParentalLeave":true}]}
                """,
                (c, ct) => Box(c.TeacherAbsences.GetReasonsAsync(true, ct: ct)))
        };

        public static IEnumerable<object[]> All => Calls.Select(c => new object[] { c.Name });
        public static IEnumerable<object[]> Reading => Calls.Where(c => !c.IsWriting).Select(c => new object[] { c.Name });
        public static IEnumerable<object[]> Writing => Calls.Where(c => c.IsWriting).Select(c => new object[] { c.Name });
        public static IEnumerable<object[]> WithJsonBody => Calls.Where(c => c.Body != null).Select(c => new object[] { c.Name });
        public static PlatformCall Find(string name) => Calls.Single(c => c.Name == name);
    }
}
