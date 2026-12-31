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
