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
		public async Task<List<Period>> GetTimetableAsync(
			int elementId, EElementType elementType,
			int? startDate = null, int? endDate = null,
			CancellationToken ct = default)
		{
			try
			{
				var dtos = await ExecuteAsync<GetTimetableCommand, List<PeriodDto>>(
					"client requested timetable", "getTimetable",
					new GetTimetableCommand(elementId, elementType, startDate, endDate),
					requiresSession: true, ct);

				return MapList("getTimetable", dtos, PeriodMapper.Map);
			}
			catch (Exception ex) when (CanHandle(ex))
			{
				return HandleError<List<Period>>(ex);
			}
		}

		/// <inheritdoc/>
		public async Task<List<Period>> GetTimetableCustomizableAsync(
			GetTimetableCustomizableCommand.TimetableCustomizableOptions options,
			CancellationToken ct = default)
		{
			try
			{
				if (options == null)
					throw new ArgumentNullException(nameof(options));

				if (options.Element == null)
					throw new ArgumentException("Element must be set.", nameof(options));

				var dtos = await ExecuteAsync<GetTimetableCustomizableCommand, List<PeriodDto>>(
					"client requested customizable timetable", "getTimetable",
					new GetTimetableCustomizableCommand(options),
					requiresSession: true, ct);

				return MapList("getTimetable", dtos, PeriodMapper.Map);
			}
			catch (Exception ex) when (CanHandle(ex))
			{
				return HandleError<List<Period>>(ex);
			}
		}
	}
}