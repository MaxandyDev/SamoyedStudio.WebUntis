using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Application.Requests;
using WebUntis.OneRoster.Application.Interfaces;
using WebUntis.OneRoster.Domain.Entities;

namespace WebUntis.OneRoster.Application.Collections
{
    /// <summary>Students or teachers.</summary>
    internal sealed class PeopleCollection : OneRosterCollection<User>, IOneRosterPeople
    {
        public PeopleCollection(ApiExecutor executor, IEntityReader<User> reader, string resource) : base(executor, reader, resource)
        {
        }

        public Task<List<User>> GetBySchoolAsync(string schoolId, ListQuery? query = null, CancellationToken ct = default)
            => ReadAllAsync(() => $"schools/{ApiRequest.Segment(schoolId)}/{Resource}", query, ct);

        public Task<List<User>> GetByClassAsync(string classId, ListQuery? query = null, CancellationToken ct = default)
            => ReadAllAsync(() => $"classes/{ApiRequest.Segment(classId)}/{Resource}", query, ct);
    }
}
