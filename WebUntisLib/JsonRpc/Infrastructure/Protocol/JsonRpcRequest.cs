using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol
{
    /// <summary>JSON-RPC request.</summary>
    /// <typeparam name="TParams">Type of the parameters.</typeparam>
    public sealed class JsonRpcRequest<TParams>
    {
        /// <summary>Number of the request, repeated in the response.</summary>
        [JsonProperty("id")]
        public long Id { get; set; }

        /// <summary>Name of the API method, e.g. "getTeachers".</summary>
        [JsonProperty("method")]
        public string Method { get; set; }

        /// <summary>Parameters of the method.</summary>
        [JsonProperty("params")]
        public TParams Params { get; set; }

        /// <summary>Version of the JSON-RPC protocol.</summary>
        [JsonProperty("jsonrpc")]
        public string JsonRpc { get; set; } = "2.0";
    }
}
