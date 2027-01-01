using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Interfaces;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation for master data of one kind.</summary>
    internal class MasterDataArea<TEntity> : IMasterDataArea<TEntity>
    {
        private readonly Func<TEntity, string> _getId;

        /// <summary>Address of the list.</summary>
        protected string Path { get; }

        /// <summary>Name of the property that contains the entries in requests and responses.</summary>
        protected string ListName { get; }

        protected IRestClient Rest { get; }
        protected ApiExecutor Executor { get; }

        public MasterDataArea(ApiExecutor executor, IRestClient rest, string path, string listName, Func<TEntity, string> getId)
        {
            Executor = executor;
            Rest = rest;
            Path = path;
            ListName = listName;
            _getId = getId;
        }

        public Task<List<TEntity>> GetAllAsync(ListQuery? query = null, CancellationToken ct = default)
            => LoadAllAsync(query, Array.Empty<KeyValuePair<string, string>>(), ct);

        public Task<List<TEntity>> GetPageAsync(ListQuery query, CancellationToken ct = default)
            => Executor.QueryAsync($"Platform: {ListName}, page", () =>
            {
                ArgumentNullException.ThrowIfNull(query);
                return LoadPageAsync(query, Array.Empty<KeyValuePair<string, string>>(), ct);
            });

        public Task<TEntity> GetAsync(string id, CancellationToken ct = default)
            => Executor.QueryAsync($"Platform: {ListName}, single entry",
                () => Rest.SendAsync<TEntity>(ApiRequest.Get($"{Path}/{ApiRequest.Segment(id)}"), ct));

        /// <summary>Loads all pages with additional parameters.</summary>
        protected Task<List<TEntity>> LoadAllAsync(ListQuery? query, IReadOnlyList<KeyValuePair<string, string>> parameters, CancellationToken ct)
            => Executor.QueryAsync($"Platform: {ListName}",
                () => PageReader.ReadAllAsync(query ?? new ListQuery(), _getId, page => LoadPageAsync(page, parameters, ct)));

        private Task<List<TEntity>> LoadPageAsync(ListQuery query, IReadOnlyList<KeyValuePair<string, string>> parameters, CancellationToken ct)
            => Rest.SendAsync<List<TEntity>>(ApiRequest.Get(Path).With(query.ToParameters()).With(parameters).Unwrap(ListName), ct);
    }
}
