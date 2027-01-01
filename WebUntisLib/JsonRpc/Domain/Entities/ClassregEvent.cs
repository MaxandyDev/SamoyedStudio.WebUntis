using System;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Entry in the class register, e.g. a remark about a student.</summary>
    public sealed class ClassregEvent
    {
        /// <summary>External key of the student.</summary>
        public string StudentId { get; }

        /// <summary>Surname of the student.</summary>
        public string Surname { get; }

        /// <summary>First name of the student.</summary>
        public string ForeName { get; }

        /// <summary>Date of the event.</summary>
        public DateTime Date { get; }

        /// <summary>Short name of the subject. Can be empty.</summary>
        public string Subject { get; }

        /// <summary>Reason of the event. Can be empty.</summary>
        public string Reason { get; }

        /// <summary>Text of the entry.</summary>
        public string Text { get; }

        /// <summary>Id of the <see cref="ClassregCategory"/>, or null if the event has no reason.</summary>
        public int? CategoryId { get; }

        /// <summary>Id of the event.</summary>
        public int EventId { get; }

        /// <summary>Internal id of the lesson (not the lesson number).</summary>
        public int LessonId { get; }

        /// <summary>Time of day of the event.</summary>
        public TimeSpan Time { get; }

        /// <summary>Teachers who created and changed the entry, or null if the server does not send them.</summary>
        public ClassregEventTeachers Teachers { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public ClassregEvent(string studentId, string surname, string foreName, DateTime date,
            string subject, string reason, string text, int? categoryId,
            int eventId, int lessonId, TimeSpan time, ClassregEventTeachers teachers)
        {
            StudentId = studentId;
            Surname = surname;
            ForeName = foreName;
            Date = date;
            Subject = subject;
            Reason = reason;
            Text = text;
            CategoryId = categoryId;
            EventId = eventId;
            LessonId = lessonId;
            Time = time;
            Teachers = teachers;
        }
    }

    /// <summary>Teachers who created and last changed a class register event.</summary>
    public sealed class ClassregEventTeachers
    {
        /// <summary>Teacher who created the entry, or null if it was not a teacher.</summary>
        public ClassregEventTeacherRef CreateUser { get; }

        /// <summary>Teacher who last changed the entry, or null if it was not changed or not by a teacher.</summary>
        public ClassregEventTeacherRef UpdateUser { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public ClassregEventTeachers(ClassregEventTeacherRef createUser, ClassregEventTeacherRef updateUser)
        {
            CreateUser = createUser;
            UpdateUser = updateUser;
        }
    }

    /// <summary>Reference to a teacher in a class register event.</summary>
    public sealed class ClassregEventTeacherRef
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>Short name, or null if the school does not allow names in the API.</summary>
        public string Name { get; }

        /// <summary>External key, or null if none is set.</summary>
        public string ExternalKey { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public ClassregEventTeacherRef(int id, string name, string externalKey)
        {
            Id = id;
            Name = name;
            ExternalKey = externalKey;
        }
    }
}
