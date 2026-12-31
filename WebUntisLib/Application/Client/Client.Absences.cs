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
        public async Task<List<PeriodWithAbsence>> GetTimetableWithAbsencesAsync(
            int startDate, int endDate,
            List<string> students = null,
            bool includeFormerlyActiveStudents = false,
            bool includeExtraProperties = false,
            CancellationToken ct = default)
        {
            try
            {
                var result = await ExecuteAsync<GetTimetableWithAbsencesCommand, TimetableWithAbsencesResultDto>(
                    "Client requested timetable with absences", "getTimetableWithAbsences",
                    new GetTimetableWithAbsencesCommand(startDate, endDate, students,
                        includeFormerlyActiveStudents, includeExtraProperties),
                    requiresSession: true, ct);

                return MapResult("getTimetableWithAbsences", result,
                    r => r.PeriodsWithAbsences?.ConvertAll(PeriodWithAbsenceMapper.Map) ?? new List<PeriodWithAbsence>());
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<PeriodWithAbsence>>(ex);
            }
        }
    }
}
