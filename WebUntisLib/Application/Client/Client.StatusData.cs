using System.Threading;
using System.Threading.Tasks;
using WebUntis.Application.Commands;
using WebUntis.Domain.Entities;
using WebUntis.Domain.Exceptions;
using WebUntis.Infrastructure.Protocol.Dtos;
using WebUntis.Infrastructure.Protocol.Mappers;

namespace WebUntis.Application.Client
{
    public sealed partial class WebUntisClient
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
