using System.Text.Json;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.Common.Infrastructure.Rest;
using WebUntis.OneRoster.Application.Interfaces;
using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;

namespace WebUntis.OneRoster.Infrastructure.Protocol
{
    /// <summary>Loads entries, takes them out of the surrounding object and converts them.</summary>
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
            List<TDto> page = await LoadAsync<List<TDto>>(ApiRequest.Get(BasePath + path).With(query.ToParameters()), _listNames, ct).ConfigureAwait(false);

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
            => _map(await LoadAsync<TDto>(ApiRequest.Get(BasePath + path), _itemNames, ct).ConfigureAwait(false));

        private async Task<TContent> LoadAsync<TContent>(ApiRequest request, string[] names, CancellationToken ct)
        {
            JsonElement response = await _rest.SendAsync<JsonElement>(request, ct).ConfigureAwait(false);

            if (response.ValueKind == JsonValueKind.Object)
            {
                foreach (string name in names)
                {
                    if (!response.TryGetProperty(name, out JsonElement content) || content.ValueKind == JsonValueKind.Null)
                        continue;

                    try
                    {
                        TContent result = content.Deserialize<TContent>(RestJson.Options)!;
                        if (result is not List<TDto> list || !list.Contains(null!))
                            return result;
                    }
                    catch (JsonException ex)
                    {
                        throw new WebUntisSerializationException(request.Name, ex);
                    }
                }
            }

            throw new WebUntisSerializationException(request.Name, new InvalidOperationException($"Response contains no valid '{names[0]}'."));
        }
    }
}
