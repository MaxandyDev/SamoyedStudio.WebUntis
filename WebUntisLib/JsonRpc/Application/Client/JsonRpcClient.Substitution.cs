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
