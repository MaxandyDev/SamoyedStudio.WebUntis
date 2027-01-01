using WebUntis.Common.Application.Queries;
using WebUntis.OneRoster;

namespace WebUntis.Tests.OneRoster.Support
{
    /// <summary>Every documented endpoint with its address and the method that calls it.</summary>
    public sealed record OneRosterCall(string Path, bool IsList, string Envelope, Func<IOneRosterClient, ListQuery, CancellationToken, Task<object>> Invoke);

    public static class OneRosterCalls
    {
        private static async Task<object> Box<T>(Task<T> task) => await task;

        private static readonly OneRosterCall[] Calls =
        {
            new("orgs", true, "orgs", (c, q, ct) => Box(c.Organizations.GetAllAsync(q, ct))),
            new("orgs/id%201", false, "org", (c, _, ct) => Box(c.Organizations.GetAsync("id 1", ct))),
            new("schools", true, "orgs", (c, q, ct) => Box(c.Schools.GetAllAsync(q, ct))),
            new("schools/id%201", false, "org", (c, _, ct) => Box(c.Schools.GetAsync("id 1", ct))),
            new("users", true, "users", (c, q, ct) => Box(c.Users.GetAllAsync(q, ct))),
            new("users/id%201", false, "user", (c, _, ct) => Box(c.Users.GetAsync("id 1", ct))),
            new("students", true, "students", (c, q, ct) => Box(c.Students.GetAllAsync(q, ct))),
            new("students/id%201", false, "user", (c, _, ct) => Box(c.Students.GetAsync("id 1", ct))),
            new("teachers", true, "teachers", (c, q, ct) => Box(c.Teachers.GetAllAsync(q, ct))),
            new("teachers/id%201", false, "user", (c, _, ct) => Box(c.Teachers.GetAsync("id 1", ct))),
            new("schools/s%2F1/students", true, "users", (c, q, ct) => Box(c.Students.GetBySchoolAsync("s/1", q, ct))),
            new("schools/s%2F1/teachers", true, "users", (c, q, ct) => Box(c.Teachers.GetBySchoolAsync("s/1", q, ct))),
            new("classes/c%2F1/students", true, "users", (c, q, ct) => Box(c.Students.GetByClassAsync("c/1", q, ct))),
            new("classes/c%2F1/teachers", true, "users", (c, q, ct) => Box(c.Teachers.GetByClassAsync("c/1", q, ct))),
            new("classes", true, "classes", (c, q, ct) => Box(c.Classes.GetAllAsync(q, ct))),
            new("classes/id%201", false, "class", (c, _, ct) => Box(c.Classes.GetAsync("id 1", ct))),
            new("academicSessions", true, "academicSessions", (c, q, ct) => Box(c.AcademicSessions.GetAllAsync(q, ct))),
            new("academicSessions/id%201", false, "academicSession", (c, _, ct) => Box(c.AcademicSessions.GetAsync("id 1", ct))),
            new("enrollments", true, "enrollments", (c, q, ct) => Box(c.Enrollments.GetAllAsync(q, ct))),
            new("enrollments/id%201", false, "enrollment", (c, _, ct) => Box(c.Enrollments.GetAsync("id 1", ct))),
            new("schools/s%2F1/enrollments", true, "enrollments", (c, q, ct) => Box(c.Enrollments.GetBySchoolAsync("s/1", q, ct))),
            new("schools/s%2F1/classes/c%2F1/enrollments", true, "enrollments", (c, q, ct) => Box(c.Enrollments.GetByClassAsync("s/1", "c/1", q, ct)))
        };

        public static IEnumerable<object[]> All => Calls.Select(c => new object[] { c.Path });
        public static IEnumerable<object[]> Lists => Calls.Where(c => c.IsList).Select(c => new object[] { c.Path });
        public static OneRosterCall Find(string path) => Calls.Single(c => c.Path == path);
    }
}
