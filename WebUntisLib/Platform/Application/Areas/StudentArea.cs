using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Students;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="IStudentArea"/>.</summary>
    internal sealed class StudentArea : PersonArea<Student, StudentInput>, IStudentArea
    {
        private const string SchoolYearParameter = "schoolyearId";

        public StudentArea(ApiExecutor executor, IRestClient rest)
            : base(executor, rest, PlatformPath.V3("students"), "students", s => ApiFormat.Number(s.Id),
                new EditRules<StudentInput>(s => s.Id != null, s => s.Id != null || !string.IsNullOrWhiteSpace(s.ExternKey), "Id, ExternKey"))
        {
        }

        public Task<List<Student>> GetAllAsync(long schoolYearId, ListQuery? query = null, CancellationToken ct = default)
            => LoadAllAsync(query, new[] { new KeyValuePair<string, string>(SchoolYearParameter, ApiFormat.Number(schoolYearId)) }, ct);

        public Task<Student> GetAsync(string id, long schoolYearId, CancellationToken ct = default)
            => Executor.QueryAsync("Platform: students, single entry", () => Rest.SendAsync<Student>(
                ApiRequest.Get($"{Path}/{ApiRequest.Segment(id)}").With(SchoolYearParameter, ApiFormat.Number(schoolYearId)), ct));
    }
}
