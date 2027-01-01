using WebUntis.Common.Application.Queries;
using WebUntis.OneRoster.Domain.Entities;

namespace WebUntis.OneRoster.Application.Interfaces
{
    /// <summary>List of OneRoster entries of one kind.</summary>
    /// <typeparam name="TEntity">Kind of the entries.</typeparam>
    public interface IOneRosterCollection<TEntity> where TEntity : OneRosterEntity
    {
        /// <summary>Returns all entries. Loads as many pages as necessary.</summary>
        /// <param name="query">
        /// Filter, order and page size. Null returns everything with the default page size. Loading starts at
        /// <see cref="ListQuery.Offset"/>.
        /// </param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>All matching entries.</returns>
        Task<List<TEntity>> GetAllAsync(ListQuery? query = null, CancellationToken ct = default);

        /// <summary>Returns a single page. It is the last one if it contains fewer entries than requested.</summary>
        /// <param name="query">Filter, order, page size and number of entries to skip.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The entries of the page.</returns>
        Task<List<TEntity>> GetPageAsync(ListQuery query, CancellationToken ct = default);

        /// <summary>Returns one entry. An unknown id results in an exception with HTTP status 404.</summary>
        /// <param name="sourcedId">Id of the entry (<see cref="OneRosterEntity.SourcedId"/>).</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The entry.</returns>
        Task<TEntity> GetAsync(string sourcedId, CancellationToken ct = default);
    }
}
