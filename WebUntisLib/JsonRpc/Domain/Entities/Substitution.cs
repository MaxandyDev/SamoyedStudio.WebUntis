using System;
using System.Collections.Generic;
using WebUntis.JsonRpc.Domain.Enums;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Change to the regular timetable, e.g. a cancelled lesson or a substitute teacher.</summary>
    public sealed class Substitution
    {
        /// <summary>Type of the change.</summary>
        public ESubstitutionType Type { get; }

        /// <summary>Id of the affected lesson.</summary>
        public int LessonId { get; }

        /// <summary>Date of the affected period.</summary>
        public DateTime Date { get; }

        /// <summary>Start time.</summary>
        public TimeSpan StartTime { get; }

        /// <summary>End time.</summary>
        public TimeSpan EndTime { get; }

        /// <summary>Affected classes.</summary>
        public IReadOnlyList<SubstitutionElementRef> Klassen { get; }

        /// <summary>Teachers, with the replaced teacher in the Org properties.</summary>
        public IReadOnlyList<SubstitutionElementRef> Teachers { get; }

        /// <summary>Subjects, with the replaced subject in the Org properties.</summary>
        public IReadOnlyList<SubstitutionElementRef> Subjects { get; }

        /// <summary>Rooms, with the replaced room in the Org properties.</summary>
        public IReadOnlyList<SubstitutionElementRef> Rooms { get; }

        /// <summary>Substitution text, or null.</summary>
        public string Text { get; }

        /// <summary>Other date of a moved lesson: the original date for <see cref="Enums.ESubstitutionType.Shift"/>, the new date for <see cref="Enums.ESubstitutionType.Cancel"/>. Otherwise null.</summary>
        public RescheduleInfo Reschedule { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Substitution(ESubstitutionType type, int lessonId, DateTime date,
            TimeSpan startTime, TimeSpan endTime,
            IReadOnlyList<SubstitutionElementRef> klassen,
            IReadOnlyList<SubstitutionElementRef> teachers,
            IReadOnlyList<SubstitutionElementRef> subjects,
            IReadOnlyList<SubstitutionElementRef> rooms,
            string text, RescheduleInfo reschedule)
        {
            Type = type;
            LessonId = lessonId;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
            Klassen = klassen ?? new List<SubstitutionElementRef>();
            Teachers = teachers ?? new List<SubstitutionElementRef>();
            Subjects = subjects ?? new List<SubstitutionElementRef>();
            Rooms = rooms ?? new List<SubstitutionElementRef>();
            Text = text;
            Reschedule = reschedule;
        }
    }

    /// <summary>Reference to a class, teacher, subject or room of a substitution. The Org properties describe the element that was replaced.</summary>
    public sealed class SubstitutionElementRef
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>Short name, or null.</summary>
        public string Name { get; }

        /// <summary>External key, or null.</summary>
        public string ExternalKey { get; }

        /// <summary>Id of the replaced element, or null if nothing was replaced.</summary>
        public int? OrgId { get; }

        /// <summary>Name of the replaced element, or null.</summary>
        public string OrgName { get; }

        /// <summary>External key of the replaced element, or null.</summary>
        public string OrgExternalKey { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public SubstitutionElementRef(int id, string name, string externalKey,
            int? orgId, string orgName, string orgExternalKey)
        {
            Id = id;
            Name = name;
            ExternalKey = externalKey;
            OrgId = orgId;
            OrgName = orgName;
            OrgExternalKey = orgExternalKey;
        }
    }

    /// <summary>Date and time of a moved lesson.</summary>
    public sealed class RescheduleInfo
    {
        /// <summary>Date.</summary>
        public DateTime Date { get; }

        /// <summary>Start time.</summary>
        public TimeSpan StartTime { get; }

        /// <summary>End time.</summary>
        public TimeSpan EndTime { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public RescheduleInfo(DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
        }
    }
}
