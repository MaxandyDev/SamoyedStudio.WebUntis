using System.Collections.Generic;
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
