using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.OneRoster.Application.Interfaces;
using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;

namespace WebUntis.OneRoster.Infrastructure.Protocol
{
    /// <summary>Loads entries, and converts them.</summary>
    internal sealed class EntityReader<TDto, TEntity> : IEntityReader<TEntity>
        where TDto : EntityDto
        where TEntity : OneRosterEntity
    {
        private const string BasePath = "ims/oneroster/v1p1/";

        private readonly IRestClient _rest;
        private readonly Func<TDto, TEntity> _map;
        private readonly string[] _listNames;
        private readonly string[] _itemNames;

        public EntityReader(IRestClient rest, Func<TDto, TEntity> map, string[] listNames, string[] itemNames)
        {
            _rest = rest;
            _map = map;
            _listNames = listNames;
            _itemNames = itemNames;
        }

        public async Task<List<TEntity>> ReadPageAsync(string path, ListQuery query, CancellationToken ct)
        {
            List<TDto> page = await _rest.SendAsync<List<TDto>>(
                ApiRequest.Get(BasePath + path).With(query.ToParameters()).Unwrap(_listNames), ct).ConfigureAwait(false);

            return page.Select(_map).ToList();
        }

        public async Task<List<TEntity>> ReadAllAsync(string path, ListQuery? query, CancellationToken ct)
        {
            try
            {
                return await PageReader.ReadAllAsync(query ?? new ListQuery(), e => e.SourcedId, q => ReadPageAsync(path, q, ct)).ConfigureAwait(false);
            }
            catch (InvalidOperationException ex)
            {
                throw new WebUntisSerializationException($"GET {BasePath}{path}", ex);
            }
        }

        public async Task<TEntity> ReadAsync(string path, CancellationToken ct)
            => _map(await _rest.SendAsync<TDto>(ApiRequest.Get(BasePath + path).Unwrap(_itemNames), ct).ConfigureAwait(false));
    }
}
