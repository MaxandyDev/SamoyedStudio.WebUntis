using System.Threading;
using System.Threading.Tasks;
using WebUntis.JsonRpc.Infrastructure.Protocol;

namespace WebUntis.JsonRpc.Application.Interfaces
{
    /// <summary>Sends JSON-RPC requests to the server. Implement it to replace the HTTP communication, e.g. in tests.</summary>
    public interface IJsonRpcTransport
    {
        /// <summary>Sends one request and returns the content of its "result" field.</summary>
        /// <typeparam name="TParams">Type of the parameters.</typeparam>
        /// <typeparam name="TResult">Type the result is converted to with Newtonsoft.Json. object marks methods without a result.</typeparam>
        /// <param name="server">Complete request URL.</param>
        /// <param name="request">Request to send.</param>
        /// <param name="sessionId">Session id, or null for the login.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The converted result.</returns>
        /// <exception cref="WebUntis.Common.Domain.Exceptions.WebUntisException">The request failed.</exception>
        Task<TResult> SendAsync<TParams, TResult>(
            string server,
            JsonRpcRequest<TParams> request,
            string sessionId,
            CancellationToken ct);
    }
}
