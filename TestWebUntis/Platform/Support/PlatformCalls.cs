using WebUntis.Platform;
using WebUntis.Platform.Application.Queries;

namespace WebUntis.Tests.Platform.Support
{
    /// <summary>Every supported endpoint with its address, a complete response and the method that calls it.</summary>
    public sealed record PlatformCall(string Name, string Url, string Response, Func<IPlatformClient, CancellationToken, Task<object>> Invoke);

    public static class PlatformCalls
    {
        private static async Task<object> Box<T>(Task<T> task) => await task;

        private static readonly PlatformCall[] Calls =
        {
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
        public static PlatformCall Find(string name) => Calls.Single(c => c.Name == name);
    }
}
