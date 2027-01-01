using System.Collections;
using System.Text.Json;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Exceptions;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>Converts the content of a successful response to the expected type.</summary>
    internal static class ResponseReader
    {
        public static TResult Read<TResult>(ApiRequest request, string body)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(body);
                JsonElement content = FindContent(document.RootElement, request.ResultNames);
                TResult? result = content.Deserialize<TResult>(RestJson.Options);

                if (result == null || (result is IList list && list.Contains(null)))
                    throw new JsonException("Response contains no result or an empty entry.");

                return result;
            }
            catch (JsonException ex)
            {
                throw new WebUntisSerializationException(request.Name, ex);
            }
        }

        private static JsonElement FindContent(JsonElement root, IReadOnlyList<string> names)
        {
            if (names.Count == 0)
                return root;

            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (string name in names)
                {
                    if (root.TryGetProperty(name, out JsonElement content))
                        return content;
                }
            }

            throw new JsonException($"Response does not contain '{names[0]}'.");
        }
    }
}
