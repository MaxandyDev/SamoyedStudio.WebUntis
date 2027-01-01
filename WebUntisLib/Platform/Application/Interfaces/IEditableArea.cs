namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>
    /// Read and write access to master data of one kind. The API cannot delete entries. Writing requests are never repeated
    /// automatically. After a timeout, check whether the data was saved before you try again.
    /// </summary>
    /// <typeparam name="TEntity">Kind of the entries.</typeparam>
    /// <typeparam name="TInput">Data for creating and changing entries.</typeparam>
    public interface IEditableArea<TEntity, TInput> : IMasterDataArea<TEntity>
    {
        /// <summary>Creates entries in one request.</summary>
        /// <param name="items">New entries, at least one.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The created entries.</returns>
        Task<List<TEntity>> CreateAsync(IEnumerable<TInput> items, CancellationToken ct = default);

        /// <summary>
        /// Changes existing entries in one request. Load the entry first and use the method FromExisting of the input type, so that
        /// no other values get lost.
        /// </summary>
        /// <param name="items">Changed entries, at least one.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The changed entries.</returns>
        Task<List<TEntity>> UpdateAsync(IEnumerable<TInput> items, CancellationToken ct = default);
    }
}
