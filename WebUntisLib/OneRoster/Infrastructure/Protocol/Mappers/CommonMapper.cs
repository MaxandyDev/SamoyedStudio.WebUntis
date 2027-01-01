using System.Text.Json;
using WebUntis.OneRoster.Domain.Entities;
using WebUntis.OneRoster.Infrastructure.Protocol.Dtos;

namespace WebUntis.OneRoster.Infrastructure.Protocol.Mappers
{
    /// <summary>Conversions that several kinds of entries need.</summary>
    internal static class CommonMapper
    {
        /// <summary>Converts a name of the API to an enum value. Unknown names result in the value 0 (Unknown).</summary>
        public static TEnum ToEnum<TEnum>(string? value) where TEnum : struct, Enum
            => !string.IsNullOrEmpty(value) && char.IsLetter(value[0]) && Enum.TryParse(value, true, out TEnum result) ? result : default;

        public static EntityReference? ToReference(ReferenceDto? dto)
            => dto == null ? null : new EntityReference { SourcedId = dto.SourcedId ?? "", Type = dto.Type, Href = dto.Href };

        public static IReadOnlyList<EntityReference> ToReferences(List<ReferenceDto?>? dtos)
            => dtos == null ? Array.Empty<EntityReference>() : dtos.Where(d => d != null).Select(d => ToReference(d)!).ToArray();

        public static IReadOnlyList<string> ToTexts(List<string?>? values)
            => values == null ? Array.Empty<string>() : values.Where(v => !string.IsNullOrEmpty(v)).Select(v => v!).ToArray();

        public static IReadOnlyDictionary<string, string?> ToMetadata(JsonElement? metadata)
        {
            var result = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            if (metadata is { ValueKind: JsonValueKind.Object } values)
            {
                foreach (JsonProperty property in values.EnumerateObject())
                {
                    result[property.Name] = property.Value.ValueKind switch
                    {
                        JsonValueKind.Null => null,
                        JsonValueKind.String => property.Value.GetString(),
                        _ => property.Value.GetRawText()
                    };
                }
            }

            return result;
        }
    }
}
