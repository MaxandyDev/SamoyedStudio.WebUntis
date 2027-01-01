using System.Net;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>Completely read HTTP response.</summary>
    internal sealed record HttpReply(HttpStatusCode Status, string Reason, string Body, TimeSpan? RetryAfter)
    {
        public bool IsSuccess => (int)Status is >= 200 and < 300;
    }
}
