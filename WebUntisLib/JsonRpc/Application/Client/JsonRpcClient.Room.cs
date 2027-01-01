using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebUntis.JsonRpc.Application.Commands;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;
using WebUntis.JsonRpc.Infrastructure.Protocol.Mappers;

namespace WebUntis.JsonRpc
{
    public sealed partial class JsonRpcClient
    {
        /// <inheritdoc/>
        public async Task<List<Room>> GetRoomsAsync(CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<EmptyParamsCommand, List<RoomDto>>(
                    "Client requested all rooms", "getRooms", new EmptyParamsCommand(), requiresSession: true, ct);

                return MapList("getRooms", dtos, RoomMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<Room>>(ex);
            }
        }
    }
}
