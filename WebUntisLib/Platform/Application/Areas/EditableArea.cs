using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Interfaces;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation for master data that can be created and changed.</summary>
    internal class EditableArea<TEntity, TInput> : MasterDataArea<TEntity>, IEditableArea<TEntity, TInput>
    {
        private readonly EditRules<TInput> _rules;

        public EditableArea(ApiExecutor executor, IRestClient rest, string path, string listName, Func<TEntity, string> getId, EditRules<TInput> rules)
            : base(executor, rest, path, listName, getId)
        {
            _rules = rules;
        }

        public Task<List<TEntity>> CreateAsync(IEnumerable<TInput> items, CancellationToken ct = default) => CreateAsync(items, null, ct);

        public Task<List<TEntity>> UpdateAsync(IEnumerable<TInput> items, CancellationToken ct = default)
            => Executor.QueryAsync($"Platform: {ListName}, update",
                () => Rest.SendAsync<List<TEntity>>(ApiRequest.Put(Path, ToBody(_rules.CheckExisting(items))).Unwrap(ListName), ct));

        /// <summary>Creates entries. The function can add parameters to the request.</summary>
        protected Task<List<TEntity>> CreateAsync(IEnumerable<TInput> items, Func<ApiRequest, ApiRequest>? extend, CancellationToken ct)
            => Executor.QueryAsync($"Platform: {ListName}, create", () =>
            {
                ApiRequest request = ApiRequest.Post(Path, ToBody(_rules.CheckNew(items))).Unwrap(ListName);
                return Rest.SendAsync<List<TEntity>>(extend == null ? request : extend(request), ct);
            });

        /// <summary>Puts the entries into the object that the API expects, e.g. {"students": [...]}.</summary>
        protected object ToBody<TItem>(TItem[] items) => new Dictionary<string, TItem[]> { [ListName] = items };
    }
}
