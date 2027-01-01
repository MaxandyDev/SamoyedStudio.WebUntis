using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Interfaces;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation for people.</summary>
    internal class PersonArea<TEntity, TInput> : EditableArea<TEntity, TInput>, IPersonArea<TEntity, TInput>
    {
        public PersonArea(ApiExecutor executor, IRestClient rest, string path, string listName, Func<TEntity, string> getId, EditRules<TInput> rules)
            : base(executor, rest, path, listName, getId, rules)
        {
        }

        public Task<bool> SetNationalIdsAsync(IReadOnlyDictionary<long, string?> nationalIds, CancellationToken ct = default)
            => Executor.CommandAsync($"Platform: {ListName}, national ids", () =>
            {
                ArgumentNullException.ThrowIfNull(nationalIds);
                if (nationalIds.Count == 0)
                    throw new ArgumentException("At least one person is required.", nameof(nationalIds));

                // The API deletes the value if it receives empty text.
                NationalIdPatch[] patches = nationalIds.Select(p => new NationalIdPatch(p.Key, p.Value ?? "")).ToArray();
                return Rest.SendAsync(ApiRequest.Patch(Path, ToBody(patches)), ct);
            });

        private sealed record NationalIdPatch(long Id, string NationalId);
    }
}
