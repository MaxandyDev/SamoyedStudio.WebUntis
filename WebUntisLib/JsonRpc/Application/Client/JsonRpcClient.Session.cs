using System.Threading;
using System.Threading.Tasks;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.JsonRpc.Application.Commands;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Infrastructure.Protocol.Dtos;

namespace WebUntis.JsonRpc
{
    public sealed partial class JsonRpcClient
    {
        /// <inheritdoc/>
        public async Task<SessionInfo> StartSessionAsync(
            string user, string password, string client, CancellationToken ct = default(CancellationToken))
        {
            try
            {
                var raw = await ExecuteAsync<AuthenticateCommand, AuthenticateResultDto>(
                    "client started session", "authenticate", new AuthenticateCommand(user, password, client), requiresSession: false, ct);

                if (string.IsNullOrEmpty(raw?.SessionId))
                    throw new WebUntisSerializationException("authenticate",
                        new InvalidOperationException("Response contains no session id."));

                var sessionInfo = new SessionInfo(raw.SessionId, raw.PersonId, raw.PersonType);
                _session.SetSession(sessionInfo);
                return sessionInfo;
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<SessionInfo>(ex);
            }
        }

        /// <inheritdoc/>
        public async Task<bool> LogoutSessionAsync(CancellationToken ct = default(CancellationToken))
        {
            try
            {
                await ExecuteAsync<EmptyParamsCommand, object>("client logout from session", "logout", new EmptyParamsCommand(), requiresSession: true, ct);
                return true;
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<bool>(ex);
            }
            finally
            {
                // After a logout attempt the session must not be used again, even if the server did not answer.
                _session.Clear();
            }
        }
    }
}