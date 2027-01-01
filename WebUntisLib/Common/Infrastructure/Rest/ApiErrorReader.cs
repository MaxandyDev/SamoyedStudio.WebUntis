using System.Text.Json;
using WebUntis.Common.Domain.Exceptions;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>
    /// Translates error responses. The APIs use five different formats; unknown content results in a
    /// plain <see cref="WebUntisHttpException"/>.
    /// </summary>
    internal static class ApiErrorReader
    {
        public static WebUntisHttpException Read(string name, HttpReply reply)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(reply.Body);
                JsonElement root = document.RootElement;

                WebUntisHttpException? exception = root.ValueKind switch
                {
                    JsonValueKind.Array => ReadOneRoster(name, reply, root),
                    JsonValueKind.Object when root.TryGetProperty("errorCode", out _) => ReadPlatform(name, reply, root),
                    JsonValueKind.Object when root.TryGetProperty("title", out _) => ReadProblem(name, reply, root),
                    JsonValueKind.Object when root.TryGetProperty("error", out JsonElement error) => ReadMessaging(name, reply, error),
                    JsonValueKind.Object when root.TryGetProperty("recipientFailures", out JsonElement failures) => ReadNotification(name, reply, root, failures),
                    _ => null
                };

                if (exception != null)
                    return exception;
            }
            catch (JsonException)
            {
                // Not every error comes from the API itself, e.g. HTML pages of a proxy.
            }

            return new WebUntisHttpException(name, reply.Status, reply.Reason, reply.Body);
        }

        private static WebUntisApiException ReadPlatform(string name, HttpReply reply, JsonElement root)
        {
            var validationErrors = new List<ApiValidationError>();
            if (root.TryGetProperty("validationErrors", out JsonElement list) && list.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in list.EnumerateArray().Where(i => i.ValueKind == JsonValueKind.Object))
                {
                    validationErrors.Add(new ApiValidationError(Text(item, "path") ?? "", Text(item, "errorMessage") ?? "",
                        Text(item, "errorKey"), Text(item, "constraintValue"),
                        item.TryGetProperty("index", out JsonElement index) && index.ValueKind == JsonValueKind.Number && index.TryGetInt32(out int i) ? i : null));
                }
            }

            string message = Text(root, "errorMessage")
                             ?? (validationErrors.Count > 0
                                 ? string.Join("; ", validationErrors.Select(e => $"{e.Path}: {e.Message}"))
                                 : reply.Reason);

            return new WebUntisApiException(name, reply.Status, reply.Reason, reply.Body, message,
                Text(root, "errorCode"), Text(root, "requestId"), Text(root, "traceId"), validationErrors);
        }

        private static WebUntisApiException ReadProblem(string name, HttpReply reply, JsonElement root)
            => new(name, reply.Status, reply.Reason, reply.Body, Text(root, "detail") ?? Text(root, "title") ?? reply.Reason);

        private static WebUntisApiException? ReadMessaging(string name, HttpReply reply, JsonElement error)
        {
            if (error.ValueKind != JsonValueKind.Object || Text(error, "message") is not { } message)
                return null;

            string details = string.Join("; ", Texts(error, "details"));
            return new WebUntisApiException(name, reply.Status, reply.Reason, reply.Body,
                details.Length == 0 ? message : $"{message}: {details}");
        }

        private static WebUntisApiException ReadNotification(string name, HttpReply reply, JsonElement root, JsonElement failures)
        {
            // The ids of the recipients are left out of the message. They are part of ResponseBody.
            IEnumerable<string> reasons = failures.ValueKind != JsonValueKind.Array
                ? Array.Empty<string>()
                : failures.EnumerateArray()
                    .Where(f => f.ValueKind == JsonValueKind.Object)
                    .GroupBy(f => Text(f, "reason") ?? "?")
                    .Select(g => $"{g.Count()} x {g.Key}");

            return new WebUntisApiException(name, reply.Status, reply.Reason, reply.Body,
                $"No recipient could be reached ({string.Join(", ", reasons)})", Text(root, "status"));
        }

        private static WebUntisApiException? ReadOneRoster(string name, HttpReply reply, JsonElement root)
        {
            List<JsonElement> items = root.EnumerateArray().Where(i => i.ValueKind == JsonValueKind.Object).ToList();
            if (items.Count == 0)
                return null;

            string message = string.Join("; ", items.Select(i => Text(i, "description")).Where(d => d != null));
            return new WebUntisApiException(name, reply.Status, reply.Reason, reply.Body,
                message.Length == 0 ? reply.Reason : message, Texts(items[0], "codeMinor").FirstOrDefault());
        }

        private static string? Text(JsonElement element, string property) => Texts(element, property).FirstOrDefault();

        /// <summary>Reads a text, a number or a list of them, because the formats are not consistent.</summary>
        private static IEnumerable<string> Texts(JsonElement element, string property)
        {
            if (!element.TryGetProperty(property, out JsonElement value))
                return Array.Empty<string>();

            return (value.ValueKind == JsonValueKind.Array ? value.EnumerateArray().ToArray() : new[] { value })
                .Where(v => v.ValueKind is JsonValueKind.String or JsonValueKind.Number)
                .Select(v => v.ToString())
                .ToArray();
        }
    }
}
