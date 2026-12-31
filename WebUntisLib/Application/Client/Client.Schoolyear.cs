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
        public async Task<Schoolyear> GetCurrentSchoolyearAsync(CancellationToken ct = default)
        {
            try
            {
                // Documented as a single-item array, but servers also return the object itself.
                var dto = await ExecuteAsync<EmptyParamsCommand, CurrentSchoolyearResultDto>(
                    "Client requested current schoolyear", "getCurrentSchoolyear",
                    new EmptyParamsCommand(), requiresSession: true, ct);

                return MapResult("getCurrentSchoolyear", dto,
                    d => d.Schoolyear != null ? SchoolyearMapper.Map(d.Schoolyear) : null);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<Schoolyear>(ex);
            }
        }

        /// <inheritdoc/>
        public async Task<List<Schoolyear>> GetSchoolyearsAsync(CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<EmptyParamsCommand, List<SchoolyearDto>>(
                    "Client requested all schoolyears", "getSchoolyears",
                    new EmptyParamsCommand(), requiresSession: true, ct);

                return MapList("getSchoolyears", dtos, SchoolyearMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<Schoolyear>>(ex);
            }
        }
    }
}
