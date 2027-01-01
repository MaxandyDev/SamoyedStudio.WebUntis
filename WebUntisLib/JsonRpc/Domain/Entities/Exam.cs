using System;
using System.Collections.Generic;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Scheduled exam.</summary>
    public sealed class Exam
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>Ids of the participating classes.</summary>
        public IReadOnlyList<int> ClassIds { get; }

        /// <summary>Ids of the teachers.</summary>
        public IReadOnlyList<int> TeacherIds { get; }

        /// <summary>Ids of the participating students.</summary>
        public IReadOnlyList<int> StudentIds { get; }

        /// <summary>Id of the subject.</summary>
        public int SubjectId { get; }

        /// <summary>Date of the exam.</summary>
        public DateTime Date { get; }

        /// <summary>Start time.</summary>
        public TimeSpan StartTime { get; }

        /// <summary>End time.</summary>
        public TimeSpan EndTime { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Exam(int id, IReadOnlyList<int> classIds, IReadOnlyList<int> teacherIds,
            IReadOnlyList<int> studentIds, int subjectId,
            DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            Id = id;
            ClassIds = classIds ?? new List<int>();
            TeacherIds = teacherIds ?? new List<int>();
            StudentIds = studentIds ?? new List<int>();
            SubjectId = subjectId;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
        }
    }
}
