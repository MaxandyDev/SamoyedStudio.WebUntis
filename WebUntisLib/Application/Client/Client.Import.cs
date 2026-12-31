using System;
using System.Threading;
using System.Threading.Tasks;
using WebUntis.Application.Commands;
using WebUntis.Domain.Exceptions;

namespace WebUntis.Application.Client
{
    public sealed partial class WebUntisClient
    {
        // As seconds this would be the year 5138, as milliseconds it is March 1973.
        private const long MillisecondsThreshold = 100_000_000_000;

        /// <inheritdoc/>
        public async Task<long> GetLatestImportTimeAsync(CancellationToken ct = default)
        {
            try
            {
                return await ExecuteAsync<EmptyParamsCommand, long>(
                    "Client requested latest import time", "getLatestImportTime",
                    new EmptyParamsCommand(), requiresSession: true, ct);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<long>(ex);
            }
        }

        /// <inheritdoc/>
        public async Task<DateTime> GetLatestImportDateTimeAsync(CancellationToken ct = default)
        {
            try
            {
                long timestamp = await ExecuteAsync<EmptyParamsCommand, long>(
                    "Client requested latest import time", "getLatestImportTime",
                    new EmptyParamsCommand(), requiresSession: true, ct);

                return MapResult("getLatestImportTime", timestamp, ToUtcDateTime);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<DateTime>(ex);
            }
        }

        private static DateTime ToUtcDateTime(long timestamp)
            => Math.Abs(timestamp) >= MillisecondsThreshold
                ? DateTimeOffset.FromUnixTimeMilliseconds(timestamp).UtcDateTime
                : DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime;
    }
}
