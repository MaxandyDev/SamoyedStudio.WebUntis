namespace WebUntis.Common.Application.Requests
{
    /// <summary>Request to a REST endpoint, independent of authentication and transport.</summary>
    internal sealed class ApiRequest
    {
        private readonly List<KeyValuePair<string, string>> _parameters = new();

        public HttpMethod Method { get; }
        public string Path { get; }
        public object? Body { get; }

        /// <summary>Name for messages. Contains no parameters, because these can contain personal data.</summary>
        public string Name => $"{Method} {Path}";

        private ApiRequest(HttpMethod method, string path, object? body)
        {
            Method = method;
            Path = path;
            Body = body;
        }

        /// <param name="path">Path relative to the gateway. Values must be escaped with <see cref="Segment"/>.</param>
        public static ApiRequest Get(string path) => new(HttpMethod.Get, path, null);
        public static ApiRequest Post(string path, object body) => new(HttpMethod.Post, path, body);
        public static ApiRequest Put(string path, object body) => new(HttpMethod.Put, path, body);
        public static ApiRequest Patch(string path, object body) => new(HttpMethod.Patch, path, body);
        public static ApiRequest Delete(string path, object? body = null) => new(HttpMethod.Delete, path, body);

        /// <summary>Adds a query parameter. Null is ignored.</summary>
        public ApiRequest With(string name, string? value)
        {
            if (value != null)
                _parameters.Add(new(name, value));
            return this;
        }

        public ApiRequest With(IEnumerable<KeyValuePair<string, string>> parameters)
        {
            _parameters.AddRange(parameters);
            return this;
        }

        /// <summary>Escapes a value for use in <see cref="Path"/>.</summary>
        public static string Segment(string value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);

            // "." and ".." are not escaped by EscapeDataString and would change the path.
            if (value is "." or "..")
                throw new ArgumentException("The id is invalid.", nameof(value));

            return Uri.EscapeDataString(value);
        }

        public Uri BuildUri(Uri baseUrl)
        {
            string query = string.Join("&", _parameters.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
            return new Uri(baseUrl.AbsoluteUri.TrimEnd('/') + "/" + Path.TrimStart('/') + (query.Length == 0 ? "" : "?" + query));
        }
    }
}
