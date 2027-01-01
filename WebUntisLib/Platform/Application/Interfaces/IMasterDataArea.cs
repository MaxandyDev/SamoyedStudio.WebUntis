using WebUntis.Common.Application.Queries;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>Read access to master data of one kind.</summary>
    /// <typeparam name="TEntity">Kind of the entries.</typeparam>
    public interface IMasterDataArea<TEntity>
    {
        /// <summary>Returns all entries. Loads as many pages as necessary.</summary>
        /// <param name="query">Filter, order and page size. Null returns everything with the default page size.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All matching entries.</returns>
        Task<List<TEntity>> GetAllAsync(ListQuery? query = null, CancellationToken ct = default);

        /// <summary>Returns a single page. It is the last one if it contains fewer entries than requested.</summary>
        /// <param name="query">Filter, order, page size and number of entries to skip.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The entries of the page.</returns>
        Task<List<TEntity>> GetPageAsync(ListQuery query, CancellationToken ct = default);

        /// <summary>Returns one entry. An unknown id results in an exception with HTTP status 404.</summary>
        /// <param name="id">External id of the entry. For users this is the ExternUuid.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The entry.</returns>
        Task<TEntity> GetAsync(string id, CancellationToken ct = default);
    }
}
