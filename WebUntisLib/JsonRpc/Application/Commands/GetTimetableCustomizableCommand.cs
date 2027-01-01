using System.Collections.Generic;
using Newtonsoft.Json;
using WebUntis.JsonRpc.Domain.Enums;

namespace WebUntis.JsonRpc.Application.Commands
{
    /// <summary>Contains the options for <see cref="WebUntis.JsonRpc.IJsonRpcClient.GetTimetableCustomizableAsync"/>.</summary>
    public sealed class GetTimetableCustomizableCommand
    {
        /// <summary>Options sent to the server.</summary>
        [JsonProperty("options")]
        public TimetableCustomizableOptions Options { get; }

        /// <summary>Creates the command.</summary>
        /// <param name="options">Options for the timetable.</param>
        public GetTimetableCustomizableCommand(TimetableCustomizableOptions options)
        {
            Options = options;
        }

        /// <summary>Options for a timetable with additional fields. Options that are not set use the default of the server.</summary>
        public sealed class TimetableCustomizableOptions
        {
            /// <summary>Element whose timetable is requested. Required.</summary>
            [JsonProperty("element")]
            public TimetableElement Element { get; set; }

            /// <summary>First day in the format YYYYMMDD. Default: today.</summary>
            [JsonProperty("startDate", NullValueHandling = NullValueHandling.Ignore)]
            public int? StartDate { get; set; }

            /// <summary>Last day in the format YYYYMMDD. Default: today.</summary>
            [JsonProperty("endDate", NullValueHandling = NullValueHandling.Ignore)]
            public int? EndDate { get; set; }

            /// <summary>true returns the base timetable without bookings and other changes.</summary>
            [JsonProperty("onlyBaseTimetable", NullValueHandling = NullValueHandling.Ignore)]
            public bool? OnlyBaseTimetable { get; set; }

            /// <summary>Fills <c>BookingText</c> and <c>BookingRemark</c>.</summary>
            [JsonProperty("showBooking", NullValueHandling = NullValueHandling.Ignore)]
            public bool? ShowBooking { get; set; }

            /// <summary>Fills <c>Info</c>.</summary>
            [JsonProperty("showInfo", NullValueHandling = NullValueHandling.Ignore)]
            public bool? ShowInfo { get; set; }

            /// <summary>Fills <c>SubstitutionText</c>.</summary>
            [JsonProperty("showSubstText", NullValueHandling = NullValueHandling.Ignore)]
            public bool? ShowSubstText { get; set; }

            /// <summary>Fills <c>LessonText</c>.</summary>
            [JsonProperty("showLsText", NullValueHandling = NullValueHandling.Ignore)]
            public bool? ShowLsText { get; set; }

            /// <summary>Fills <c>LessonNumber</c>.</summary>
            [JsonProperty("showLsNumber", NullValueHandling = NullValueHandling.Ignore)]
            public bool? ShowLsNumber { get; set; }

            /// <summary>Fills <c>StudentGroup</c>.</summary>
            [JsonProperty("showStudentgroup", NullValueHandling = NullValueHandling.Ignore)]
            public bool? ShowStudentgroup { get; set; }

            /// <summary>Fields to return for classes: "id", "name", "longname", "externalkey". Default: only "id".</summary>
            [JsonProperty("klasseFields", NullValueHandling = NullValueHandling.Ignore)]
            public List<string> KlasseFields { get; set; }

            /// <summary>Fields to return for rooms: "id", "name", "longname", "externalkey". Default: only "id".</summary>
            [JsonProperty("roomFields", NullValueHandling = NullValueHandling.Ignore)]
            public List<string> RoomFields { get; set; }

            /// <summary>Fields to return for subjects: "id", "name", "longname", "externalkey". Default: only "id".</summary>
            [JsonProperty("subjectFields", NullValueHandling = NullValueHandling.Ignore)]
            public List<string> SubjectFields { get; set; }

            /// <summary>Fields to return for teachers: "id", "name", "longname", "externalkey". Default: only "id".</summary>
            [JsonProperty("teacherFields", NullValueHandling = NullValueHandling.Ignore)]
            public List<string> TeacherFields { get; set; }
        }

        /// <summary>Element (class, teacher, subject, room or student) whose timetable is requested.</summary>
        public sealed class TimetableElement
        {
            /// <summary>Internal id, name or external key, depending on <see cref="KeyType"/>.</summary>
            [JsonProperty("id")]
            public object Id { get; set; }

            /// <summary>Numeric element type, see <see cref="EElementType"/>.</summary>
            [JsonProperty("type")]
            public int Type { get; set; }

            /// <summary>"name", "externalkey" or null for the internal id.</summary>
            [JsonProperty("keyType", NullValueHandling = NullValueHandling.Ignore)]
            public string KeyType { get; set; }

            /// <summary>Creates a reference to an element.</summary>
            /// <param name="id">Internal id (number), name or external key, matching <paramref name="keyType"/>.</param>
            /// <param name="type">Type of the element.</param>
            /// <param name="keyType">Meaning of <paramref name="id"/>.</param>
            public TimetableElement(object id, EElementType type, EKeyType keyType = EKeyType.Id)
            {
                Id = id;
                Type = (int)type;
                KeyType = keyType switch
                {
                    EKeyType.Name => "name",
                    EKeyType.ExternalKey => "externalkey",
                    _ => null
                };
            }
        }
    }
}
