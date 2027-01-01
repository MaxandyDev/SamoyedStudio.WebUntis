using WebUntis.Common.Application.Queries;
using WebUntis.OneRoster.Domain.Entities;

namespace WebUntis.OneRoster.Application.Interfaces
{
    /// <summary>Loads entries of one kind from the server.</summary>
    internal interface IEntityReader<TEntity> where TEntity : OneRosterEntity
    {
        Task<List<TEntity>> ReadPageAsync(string path, ListQuery query, CancellationToken ct);

        Task<List<TEntity>> ReadAllAsync(string path, ListQuery? query, CancellationToken ct);

        Task<TEntity> ReadAsync(string path, CancellationToken ct);
    }
}
