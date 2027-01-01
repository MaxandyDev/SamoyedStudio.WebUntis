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
        private readonly string _path;
        private readonly string _resultName;
        private readonly Func<TEntity, long> _getId;

        protected IRestClient Rest { get; }
        protected ApiExecutor Executor { get; }

        public MasterDataArea(ApiExecutor executor, IRestClient rest, string path, string resultName, Func<TEntity, long> getId)
        {
            Executor = executor;
            Rest = rest;
            _path = path;
            _resultName = resultName;
            _getId = getId;
        }

        public Task<List<TEntity>> GetAllAsync(ListQuery? query = null, CancellationToken ct = default)
            => Executor.QueryAsync($"Platform: {_resultName}", () => PageReader.ReadAllAsync(query ?? new ListQuery(),
                entity => ApiFormat.Number(_getId(entity)), page => LoadPageAsync(page, ct)));

        public Task<List<TEntity>> GetPageAsync(ListQuery query, CancellationToken ct = default)
            => Executor.QueryAsync($"Platform: {_resultName}, page", () =>
            {
                ArgumentNullException.ThrowIfNull(query);
                return LoadPageAsync(query, ct);
            });

        public Task<TEntity> GetAsync(string externKey, CancellationToken ct = default)
            => Executor.QueryAsync($"Platform: {_resultName}, single entry",
                () => Rest.SendAsync<TEntity>(ApiRequest.Get($"{_path}/{ApiRequest.Segment(externKey)}"), ct));

        private Task<List<TEntity>> LoadPageAsync(ListQuery query, CancellationToken ct)
            => Rest.SendAsync<List<TEntity>>(ApiRequest.Get(_path).With(query.ToParameters()).Unwrap(_resultName), ct);
    }
}
