using WebUntis.Common.Application.Requests;

namespace WebUntis.Platform.Application.Queries
{
    /// <summary>Query parameters that can contain several ids.</summary>
    internal static class IdParameters
    {
        private const int Maximum = 50;

        /// <summary>Adds ids and returns whether there were any.</summary>
        public static bool Add(ApiRequest request, string name, IEnumerable<long> ids) => Add(request, name, ids.Select(ApiFormat.Number));

        /// <summary>Adds external ids and returns whether there were any.</summary>
        public static bool Add(ApiRequest request, string name, IEnumerable<string> keys)
        {
            string[] values = keys.Distinct().ToArray();
            if (values.Length > Maximum)
                throw new ArgumentException($"The API accepts at most {Maximum} values for '{name}'.");

            request.WithAll(name, values);
            return values.Length > 0;
        }
    }
}
