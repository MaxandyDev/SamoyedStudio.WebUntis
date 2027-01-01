using System.Text.Json;
using WebUntis.Common.Infrastructure.Rest;

namespace WebUntis.Tests.Platform.Support
{
    /// <summary>Lists all single values of a JSON text, so that two texts can be compared independent of structure and case.</summary>
    public static class JsonLeaves
    {
        public static HashSet<string> Of(string json)
        {
            using JsonDocument document = JsonDocument.Parse(json);
            return Collect(document.RootElement, "").Select(l => l.ToLowerInvariant()).ToHashSet();
        }

        public static HashSet<string> OfObject(object value) => Of(JsonSerializer.Serialize(value, RestJson.Options));

        private static IEnumerable<string> Collect(JsonElement element, string path) => element.ValueKind switch
        {
            JsonValueKind.Object => element.EnumerateObject().SelectMany(p => Collect(p.Value, $"{path}.{p.Name}")),
            JsonValueKind.Array => element.EnumerateArray().SelectMany((e, i) => Collect(e, $"{path}[{i}]")),
            _ => new[] { $"{path} = {element}" }
        };
    }
}
