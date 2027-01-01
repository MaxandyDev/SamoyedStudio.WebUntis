using WebUntis.Common.Application.Requests;

namespace WebUntis.Common.Application.Interfaces
{
    /// <summary>Sends authenticated requests to the OneRoster and Platform APIs.</summary>
    internal interface IRestClient
    {
        /// <summary>Sends a request and returns the content of the response.</summary>
        Task<TResult> SendAsync<TResult>(ApiRequest request, CancellationToken ct);

        /// <summary>Sends a request whose response has no content.</summary>
        Task SendAsync(ApiRequest request, CancellationToken ct);
    }
}
