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
        public async Task<List<TimegridDay>> GetTimegridAsync(CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<EmptyParamsCommand, List<TimegridDayDto>>(
                    "Client requested timegrid", "getTimegridUnits", new EmptyParamsCommand(), requiresSession: true, ct);

                return MapList("getTimegridUnits", dtos, TimegridDayMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<TimegridDay>>(ex);
            }
        }
    }
}
