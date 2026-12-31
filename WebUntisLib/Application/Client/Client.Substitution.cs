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
        public async Task<List<Substitution>> GetSubstitutionsAsync(
            int startDate, int endDate, int departmentId = 0,
            CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<GetSubstitutionsCommand, List<SubstitutionDto>>(
                    "Client requested substitutions", "getSubstitutions",
                    new GetSubstitutionsCommand(startDate, endDate, departmentId),
                    requiresSession: true, ct);

                return MapList("getSubstitutions", dtos, SubstitutionMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<Substitution>>(ex);
            }
        }
    }
}
