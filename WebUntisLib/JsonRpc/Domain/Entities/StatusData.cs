using System.Collections.Generic;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Colors that WebUntis uses for lesson types and period codes.</summary>
    public sealed class StatusData
    {
        /// <summary>Colors of the lesson types ("ls", "oh", "sb", "bs", "ex").</summary>
        public IReadOnlyList<TypeColorInfo> LessonTypes { get; }

        /// <summary>Colors of the period codes ("cancelled", "irregular").</summary>
        public IReadOnlyList<TypeColorInfo> Codes { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public StatusData(IReadOnlyList<TypeColorInfo> lessonTypes, IReadOnlyList<TypeColorInfo> codes)
        {
            LessonTypes = lessonTypes ?? new List<TypeColorInfo>();
            Codes = codes ?? new List<TypeColorInfo>();
        }
    }

    /// <summary>Colors of one lesson type or period code.</summary>
    public sealed class TypeColorInfo
    {
        /// <summary>Abbreviation used by the API, e.g. "ls" or "cancelled".</summary>
        public string Key { get; }

        /// <summary>Foreground color as RRGGBB, or null if none is set.</summary>
        public string ForeColor { get; }

        /// <summary>Background color as RRGGBB, or null if none is set.</summary>
        public string BackColor { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public TypeColorInfo(string key, string foreColor, string backColor)
        {
            Key = key;
            ForeColor = foreColor;
            BackColor = backColor;
        }
    }
}
