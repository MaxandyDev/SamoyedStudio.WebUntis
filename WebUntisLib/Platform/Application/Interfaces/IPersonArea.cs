namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>Read and write access to people in the master data.</summary>
    /// <typeparam name="TEntity">Kind of the people.</typeparam>
    /// <typeparam name="TInput">Data for creating and changing people.</typeparam>
    public interface IPersonArea<TEntity, TInput> : IEditableArea<TEntity, TInput>
    {
        /// <summary>Changes only the national ids. All other data remains unchanged.</summary>
        /// <param name="nationalIds">Internal id of each person and the new national id. Null or empty text deletes it.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>true if the ids were changed, false after a logged error.</returns>
        Task<bool> SetNationalIdsAsync(IReadOnlyDictionary<long, string?> nationalIds, CancellationToken ct = default);
    }
}
