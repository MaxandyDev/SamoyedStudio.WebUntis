using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;

namespace WebUntis.Tests.JsonRpc.Support
{
    public sealed record RecordedRequest(HttpMethod HttpMethod, string Url, string ContentType, string Cookie, JObject Body)
    {
        public string Method => (string)Body["method"];
        public JToken Params => Body["params"];
    }

    /// <summary>
    /// Replaces the WebUntis server. authenticate always succeeds unless AuthenticateBody is changed.
    /// All other methods return the configured response. "$ID" is replaced with the id of the request.
    /// </summary>
    public sealed class FakeHttpHandler : HttpMessageHandler
    {
        public const string DefaultSessionId = "644AFBF2C1B592B68C6B04938BD26965";

        public List<RecordedRequest> Requests { get; } = new();
        public RecordedRequest LastRequest => Requests[^1];

        public string AuthenticateBody { get; set; } =
            "{\"jsonrpc\":\"2.0\",\"id\":\"$ID\",\"result\":{\"sessionId\":\"" + DefaultSessionId + "\",\"personType\":2,\"personId\":17}}";

        public string Body { get; set; } = "";
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        public Exception Exception { get; set; }
        public bool NeverAnswer { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            JObject body = JObject.Parse(await request.Content.ReadAsStringAsync(ct));
            string cookie = request.Headers.TryGetValues("Cookie", out var values) ? string.Join("; ", values) : null;
            var recorded = new RecordedRequest(request.Method, request.RequestUri.AbsoluteUri,
                request.Content.Headers.ContentType?.MediaType, cookie, body);
            Requests.Add(recorded);

            bool isLogin = recorded.Method == "authenticate";
            if (!isLogin)
            {
                if (NeverAnswer)
                    await Task.Delay(Timeout.Infinite, ct);
                if (Exception != null)
                    throw Exception;
            }

            string text = (isLogin ? AuthenticateBody : Body).Replace("$ID", (string)body["id"]);
            return new HttpResponseMessage(isLogin ? HttpStatusCode.OK : Status)
            {
                Content = new StringContent(text, Encoding.UTF8, "application/json")
            };
        }
    }
}
