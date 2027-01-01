using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WebUntis.JsonRpc.Infrastructure.Protocol
{
    internal sealed class JsonRpcResponse<TResult>
    {
        [JsonProperty("jsonrpc")]
        public string JsonRpc { get; set; }

        /// <summary>
        /// Id of the request. The server returns it as a number or a string;
        /// in error responses it can also be null or an arbitrary text.
        /// </summary>
        [JsonProperty("id")]
        public JToken Id { get; set; }

        [JsonProperty("result")]
        public TResult Result { get; set; }

        [JsonProperty("error")]
        public JsonRpcError Error { get; set; }
    }

    internal sealed class JsonRpcError
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public object Data { get; set; }
    }
}
