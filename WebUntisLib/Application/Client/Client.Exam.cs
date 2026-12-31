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
