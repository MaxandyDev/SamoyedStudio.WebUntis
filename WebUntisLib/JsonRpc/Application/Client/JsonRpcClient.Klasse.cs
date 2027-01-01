using WebUntis.JsonRpc.Application.Commands;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;
using WebUntis.JsonRpc.Infrastructure.Protocol.Mappers;

namespace WebUntis.JsonRpc
{
    public sealed partial class JsonRpcClient
    {
        /// <inheritdoc/>
        public async Task<List<SchoolClass>> GetSchoolClassesAsync(CancellationToken ct = default, int? schoolYearId = null)
        {
            try
            {
                var dtos = await ExecuteAsync<GetSchoolClassesCommand, List<SchoolClassDto>>(
                    "Client requested all school classes", "getKlassen", new GetSchoolClassesCommand(schoolYearId), requiresSession: true, ct);

                return MapList("getKlassen", dtos, SchoolClassMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<SchoolClass>>(ex);
            }
        }
    }
}
