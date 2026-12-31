using System.Threading;
using System.Threading.Tasks;
using WebUntis.Application.Commands;
using WebUntis.Domain.Enums;
using WebUntis.Domain.Exceptions;

namespace WebUntis.Application.Client
{
    public sealed partial class WebUntisClient
    {
        /// <inheritdoc/>
        public async Task<int> GetPersonIdAsync(
            EPersonType type, string surname, string foreName,
            int dateOfBirth = 0, CancellationToken ct = default)
        {
            try
            {
                return await ExecuteAsync<GetPersonIdCommand, int>(
                    "Client searched for person id", "getPersonId",
                    new GetPersonIdCommand(type, surname, foreName, dateOfBirth),
                    requiresSession: true, ct);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<int>(ex);
            }
        }
    }
}
