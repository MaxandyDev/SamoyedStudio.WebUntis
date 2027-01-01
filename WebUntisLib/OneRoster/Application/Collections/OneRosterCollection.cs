using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Application.Requests;
using WebUntis.OneRoster.Application.Interfaces;
using WebUntis.OneRoster.Domain.Entities;

namespace WebUntis.OneRoster.Application.Collections
{
    /// <summary>Default implementation for lists of one kind.</summary>
    internal class OneRosterCollection<TEntity> : IOneRosterCollection<TEntity> where TEntity : OneRosterEntity
    {
        private readonly ApiExecutor _executor;
        private readonly IEntityReader<TEntity> _reader;

        /// <summary>Name of the list in the address, e.g. "students".</summary>
        protected string Resource { get; }

        public OneRosterCollection(ApiExecutor executor, IEntityReader<TEntity> reader, string resource)
        {
            _executor = executor;
            _reader = reader;
            Resource = resource;
        }

        public Task<List<TEntity>> GetAllAsync(ListQuery? query = null, CancellationToken ct = default)
            => ReadAllAsync(() => Resource, query, ct);

        public Task<List<TEntity>> GetPageAsync(ListQuery query, CancellationToken ct = default)
            => _executor.QueryAsync($"OneRoster: {Resource}, page", () =>
            {
                ArgumentNullException.ThrowIfNull(query);
                return _reader.ReadPageAsync(Resource, query, ct);
            });

        public Task<TEntity> GetAsync(string sourcedId, CancellationToken ct = default)
            => _executor.QueryAsync($"OneRoster: {Resource}, single entry",
                () => _reader.ReadAsync($"{Resource}/{ApiRequest.Segment(sourcedId)}", ct));

        /// <summary>Loads a list. The path is built inside the error handling, so that invalid ids are treated like other errors.</summary>
        protected Task<List<TEntity>> ReadAllAsync(Func<string> buildPath, ListQuery? query, CancellationToken ct)
            => _executor.QueryAsync($"OneRoster: {Resource}", () => _reader.ReadAllAsync(buildPath(), query, ct));
    }
}
