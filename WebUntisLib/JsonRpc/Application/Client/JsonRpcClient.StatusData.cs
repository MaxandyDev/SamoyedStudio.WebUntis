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
        public async Task<StatusData> GetStatusDataAsync(CancellationToken ct = default)
        {
            try
            {
                var dto = await ExecuteAsync<EmptyParamsCommand, StatusDataDto>(
                    "Client requested status data", "getStatusData", new EmptyParamsCommand(), requiresSession: true, ct);

                return MapResult("getStatusData", dto, StatusDataMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<StatusData>(ex);
            }
        }
    }
}
