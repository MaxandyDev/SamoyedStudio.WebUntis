using WebUntis.JsonRpc.Application.Commands;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;
using WebUntis.JsonRpc.Infrastructure.Protocol.Mappers;

namespace WebUntis.JsonRpc
{
    public sealed partial class JsonRpcClient
    {
        /// <inheritdoc/>
        public async Task<List<Teacher>> GetTeachersAsync(CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<EmptyParamsCommand, List<TeacherDto>>(
                    "Client requested all teachers", "getTeachers", new EmptyParamsCommand(), requiresSession: true, ct);

                return MapList("getTeachers", dtos, TeacherMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<Teacher>>(ex);
            }
        }
    }
}
