using System;
using System.Collections.Generic;
using WebUntis.JsonRpc.Domain.Enums;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Single period of a timetable.</summary>
    public sealed class Period
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; }

        /// <summary>Date of the period.</summary>
        public DateTime Date { get; }

        /// <summary>Start time.</summary>
        public TimeSpan StartTime { get; }

        /// <summary>End time.</summary>
        public TimeSpan EndTime { get; }

        /// <summary>Ids of the classes. Empty if the server sends no ids.</summary>
        public IReadOnlyList<int> KlassenIds { get; }

        /// <summary>Ids of the teachers. Empty if the server sends no ids.</summary>
        public IReadOnlyList<int> TeacherIds { get; }

        /// <summary>Ids of the subjects. Empty if the server sends no ids.</summary>
        public IReadOnlyList<int> SubjectIds { get; }

        /// <summary>Ids of the rooms. Empty if the server sends no ids.</summary>
        public IReadOnlyList<int> RoomIds { get; }

        /// <summary>Type of the period.</summary>
        public ELessonType LessonType { get; }

        /// <summary>Shows whether the period is cancelled or irregular.</summary>
        public EPeriodCode Code { get; }

        /// <summary>Text of the lesson, or null.</summary>
        public string LessonText { get; }

        /// <summary>Statistical flags of the lesson, or null.</summary>
        public string StatFlags { get; }

        /// <summary>Activity type of the lesson, or null.</summary>
        public string ActivityType { get; }

        // Only available through GetTimetableCustomizableAsync with the matching options.
        /// <summary>Classes with the fields requested through <c>KlasseFields</c>.</summary>
        public IReadOnlyList<PeriodElementRef> Klassen { get; }

        /// <summary>Teachers with the fields requested through <c>TeacherFields</c>.</summary>
        public IReadOnlyList<PeriodElementRef> Teachers { get; }

        /// <summary>Subjects with the fields requested through <c>SubjectFields</c>.</summary>
        public IReadOnlyList<PeriodElementRef> Subjects { get; }

        /// <summary>Rooms with the fields requested through <c>RoomFields</c>.</summary>
        public IReadOnlyList<PeriodElementRef> Rooms { get; }

        /// <summary>Period information. Requires <c>ShowInfo</c>.</summary>
        public string Info { get; }

        /// <summary>Substitution text from Untis. Requires <c>ShowSubstText</c>.</summary>
        public string SubstitutionText { get; }

        /// <summary>Number of the lesson. Requires <c>ShowLsNumber</c>.</summary>
        public int? LessonNumber { get; }

        /// <summary>Name of the student group. Requires <c>ShowStudentgroup</c>.</summary>
        public string StudentGroup { get; }

        /// <summary>Remark of the booking. Requires <c>ShowBooking</c>.</summary>
        public string BookingRemark { get; }

        /// <summary>Text of the booking. Requires <c>ShowBooking</c>.</summary>
        public string BookingText { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Period(long id, DateTime date, TimeSpan startTime, TimeSpan endTime,
            IReadOnlyList<int> klassenIds, IReadOnlyList<int> teacherIds,
            IReadOnlyList<int> subjectIds, IReadOnlyList<int> roomIds,
            ELessonType lessonType, EPeriodCode code,
            string lessonText, string statFlags, string activityType,
            IReadOnlyList<PeriodElementRef> klassen = null, IReadOnlyList<PeriodElementRef> teachers = null,
            IReadOnlyList<PeriodElementRef> subjects = null, IReadOnlyList<PeriodElementRef> rooms = null,
            string info = null, string substitutionText = null, int? lessonNumber = null,
            string studentGroup = null, string bookingRemark = null, string bookingText = null)
        {
            Id = id;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
            KlassenIds = klassenIds ?? new List<int>();
            TeacherIds = teacherIds ?? new List<int>();
            SubjectIds = subjectIds ?? new List<int>();
            RoomIds = roomIds ?? new List<int>();
            LessonType = lessonType;
            Code = code;
            LessonText = lessonText;
            StatFlags = statFlags;
            ActivityType = activityType;
            Klassen = klassen ?? new List<PeriodElementRef>();
            Teachers = teachers ?? new List<PeriodElementRef>();
            Subjects = subjects ?? new List<PeriodElementRef>();
            Rooms = rooms ?? new List<PeriodElementRef>();
            Info = info;
            SubstitutionText = substitutionText;
            LessonNumber = lessonNumber;
            StudentGroup = studentGroup;
            BookingRemark = bookingRemark;
            BookingText = bookingText;
        }
    }
}
