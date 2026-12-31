using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebUntis.Application.Commands;
using WebUntis.Domain.Entities;
using WebUntis.Domain.Enums;
using WebUntis.Domain.Exceptions;
using WebUntis.Infrastructure.Protocol.Dtos;
using WebUntis.Infrastructure.Protocol.Mappers;

namespace WebUntis.Application.Client
{
    public sealed partial class WebUntisClient
    {
        /// <inheritdoc/>
        public async Task<List<ClassregEvent>> GetClassregEventsAsync(
            int startDate, int endDate, CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<GetClassregEventsCommand, List<ClassregEventDto>>(
                    "Client requested classreg events", "getClassregEvents",
                    new GetClassregEventsCommand(startDate, endDate),
                    requiresSession: true, ct);

                return MapList("getClassregEvents", dtos, ClassregEventMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<ClassregEvent>>(ex);
            }
        }

        /// <inheritdoc/>
        public async Task<List<ClassregEvent>> GetClassregEventsForElementAsync(
            int startDate, int endDate,
            object elementId, EElementType elementType, EKeyType keyType = EKeyType.Id,
            CancellationToken ct = default)
        {
            try
            {
                if (elementId == null)
                    throw new ArgumentNullException(nameof(elementId));

                if (elementType != EElementType.Klasse && elementType != EElementType.Student)
                    throw new ArgumentException("Only Klasse and Student are supported.", nameof(elementType));

                var dtos = await ExecuteAsync<GetClassregEventsForElementCommand, List<ClassregEventDto>>(
                    "Client requested classreg events for element", "getClassregEvents",
                    new GetClassregEventsForElementCommand(startDate, endDate, elementId, elementType, keyType),
                    requiresSession: true, ct);

                return MapList("getClassregEvents", dtos, ClassregEventMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<ClassregEvent>>(ex);
            }
        }
    }
}
