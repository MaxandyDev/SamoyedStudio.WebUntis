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
