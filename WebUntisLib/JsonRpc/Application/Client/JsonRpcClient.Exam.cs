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
        public async Task<List<Exam>> GetExamsAsync(
            int examTypeId, int startDate, int endDate,
            CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<GetExamsCommand, List<ExamDto>>(
                    "Client requested exams", "getExams",
                    new GetExamsCommand(examTypeId, startDate, endDate),
                    requiresSession: true, ct);

                return MapList("getExams", dtos, ExamMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<Exam>>(ex);
            }
        }

        /// <inheritdoc/>
        public async Task<List<ExamType>> GetExamTypesAsync(CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<EmptyParamsCommand, List<ExamTypeDto>>(
                    "Client requested exam types", "getExamTypes",
                    new EmptyParamsCommand(), requiresSession: true, ct);

                return MapList("getExamTypes", dtos, ExamTypeMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<ExamType>>(ex);
            }
        }
    }
}
