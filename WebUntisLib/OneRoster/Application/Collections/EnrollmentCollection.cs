using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Application.Requests;
using WebUntis.OneRoster.Application.Interfaces;
using WebUntis.OneRoster.Domain.Entities;

namespace WebUntis.OneRoster.Application.Collections
{
    /// <summary>Participation in lessons.</summary>
    internal sealed class EnrollmentCollection : OneRosterCollection<Enrollment>, IOneRosterEnrollments
    {
        public EnrollmentCollection(ApiExecutor executor, IEntityReader<Enrollment> reader) : base(executor, reader, "enrollments")
        {
        }

        public Task<List<Enrollment>> GetBySchoolAsync(string schoolId, ListQuery? query = null, CancellationToken ct = default)
            => ReadAllAsync(() => $"schools/{ApiRequest.Segment(schoolId)}/{Resource}", query, ct);

        public Task<List<Enrollment>> GetByClassAsync(string schoolId, string classId, ListQuery? query = null, CancellationToken ct = default)
            => ReadAllAsync(() => $"schools/{ApiRequest.Segment(schoolId)}/classes/{ApiRequest.Segment(classId)}/{Resource}", query, ct);
    }
}
