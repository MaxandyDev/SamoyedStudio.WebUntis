using WebUntis.Common.Application.Requests;

namespace WebUntis.Platform.Application.Queries
{
    /// <summary>
    /// Selection of a timetable. Besides the period of time, at least one element or <see cref="ChangedAfter"/> is required.
    /// Each list can contain up to 50 entries.
    /// </summary>
    /// <example>
    /// <code>
    /// var query = new TimetableQuery
    /// {
    ///     Start = new DateTime(2026, 9, 7),
    ///     End = new DateTime(2026, 9, 12),
    ///     Classes = [123]
    /// };
    /// </code>
    /// </example>
    public sealed record TimetableQuery
    {
        /// <summary>Start in the time zone of the school.</summary>
        public required DateTime Start { get; init; }

        /// <summary>End in the time zone of the school. Periods of one school year are returned at most.</summary>
        public required DateTime End { get; init; }

        /// <summary>Internal ids of school classes.</summary>
        public IReadOnlyCollection<long> Classes { get; init; } = Array.Empty<long>();

        /// <summary>Internal ids of teachers.</summary>
        public IReadOnlyCollection<long> Teachers { get; init; } = Array.Empty<long>();

        /// <summary>Internal ids of students.</summary>
        public IReadOnlyCollection<long> Students { get; init; } = Array.Empty<long>();

        /// <summary>Internal ids of rooms.</summary>
        public IReadOnlyCollection<long> Rooms { get; init; } = Array.Empty<long>();

        /// <summary>Internal ids of lessons.</summary>
        public IReadOnlyCollection<long> Lessons { get; init; } = Array.Empty<long>();

        /// <summary>Internal ids of periods.</summary>
        public IReadOnlyCollection<long> Periods { get; init; } = Array.Empty<long>();

        /// <summary>External ids of school classes.</summary>
        public IReadOnlyCollection<string> ClassExternKeys { get; init; } = Array.Empty<string>();

        /// <summary>External ids of teachers.</summary>
        public IReadOnlyCollection<string> TeacherExternKeys { get; init; } = Array.Empty<string>();

        /// <summary>External ids of students.</summary>
        public IReadOnlyCollection<string> StudentExternKeys { get; init; } = Array.Empty<string>();

        /// <summary>External ids of rooms.</summary>
        public IReadOnlyCollection<string> RoomExternKeys { get; init; } = Array.Empty<string>();

        /// <summary>External ids of lessons.</summary>
        public IReadOnlyCollection<string> LessonExternKeys { get; init; } = Array.Empty<string>();

        /// <summary>Only periods that were changed after this time.</summary>
        public DateTimeOffset? ChangedAfter { get; init; }

        /// <summary>Only this department: id from the program Untis, not the WebUntis id. Requires another filter.</summary>
        public long? UntisDepartmentId { get; init; }

        /// <summary>Only the department with this external id. Requires another filter.</summary>
        public string? DepartmentExternKey { get; init; }

        /// <summary>true also returns the students of the periods.</summary>
        public bool IncludeStudents { get; init; }

        /// <summary>Maximum number of periods, starting with the earliest. 0 (default) returns all.</summary>
        public int Limit { get; init; }

        /// <summary>Position of the first period for paging, starting at 1. 0 (default) means no paging.</summary>
        public int Offset { get; init; }

        internal ApiRequest AddTo(ApiRequest request)
        {
            if (End < Start)
                throw new ArgumentException("The end must not be before the start.");
            ArgumentOutOfRangeException.ThrowIfNegative(Limit);
            ArgumentOutOfRangeException.ThrowIfNegative(Offset);

            request.With("start", ApiFormat.Local(Start)).With("end", ApiFormat.Local(End));

            bool hasFilter = IdParameters.Add(request, "class", Classes) | IdParameters.Add(request, "teacher", Teachers) | IdParameters.Add(request, "student", Students)
                | IdParameters.Add(request, "room", Rooms) | IdParameters.Add(request, "lesson", Lessons) | IdParameters.Add(request, "period", Periods)
                | IdParameters.Add(request, "class_ext", ClassExternKeys) | IdParameters.Add(request, "teacher_ext", TeacherExternKeys)
                | IdParameters.Add(request, "student_ext", StudentExternKeys) | IdParameters.Add(request, "room_ext", RoomExternKeys)
                | IdParameters.Add(request, "lesson_ext", LessonExternKeys);

            if (!hasFilter && ChangedAfter == null)
                throw new ArgumentException("The API requires at least one class, teacher, student, room, lesson or period, or ChangedAfter.");

            return request
                .With("dateLastModifiedAfter", ApiFormat.Utc(ChangedAfter))
                .With("untisId", UntisDepartmentId is { } id ? ApiFormat.Number(id) : null)
                .With("department_ext", DepartmentExternKey)
                .With("includeStudents", ApiFormat.Flag(IncludeStudents))
                .With("limit", Limit > 0 ? ApiFormat.Number(Limit) : null)
                .With("offset", Offset > 0 ? ApiFormat.Number(Offset) : null);
        }
    }
}
