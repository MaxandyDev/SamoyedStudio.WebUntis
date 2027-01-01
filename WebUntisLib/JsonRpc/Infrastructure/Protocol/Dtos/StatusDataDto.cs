using System.Collections.Generic;
using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    /// <summary>Top-level DTO for getStatusData. Each item in lstypes/codes is a single-key
    /// dictionary mapping the type/code name to a color scheme.</summary>
    internal sealed class StatusDataDto
    {
        [JsonProperty("lstypes")]
        public List<Dictionary<string, ColorSchemeDto>> LessonTypes { get; set; }

        [JsonProperty("codes")]
        public List<Dictionary<string, ColorSchemeDto>> Codes { get; set; }
    }

    internal sealed class ColorSchemeDto
    {
        [JsonProperty("foreColor")]
        public string ForeColor { get; set; }

        [JsonProperty("backColor")]
        public string BackColor { get; set; }
    }
}
