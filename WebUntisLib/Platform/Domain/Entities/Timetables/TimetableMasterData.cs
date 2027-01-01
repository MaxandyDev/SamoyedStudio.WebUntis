using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Names of all elements that occur in the periods of a timetable.</summary>
    public sealed class TimetableMasterData
    {
        /// <summary>School classes.</summary>
        public IReadOnlyList<TimetableElement> Classes { get; init; } = Array.Empty<TimetableElement>();

        /// <summary>Departments.</summary>
        public IReadOnlyList<TimetableElement> Departments { get; init; } = Array.Empty<TimetableElement>();

        /// <summary>Rooms.</summary>
        public IReadOnlyList<TimetableElement> Rooms { get; init; } = Array.Empty<TimetableElement>();

        /// <summary>Student groups.</summary>
        public IReadOnlyList<TimetableElement> StudentGroups { get; init; } = Array.Empty<TimetableElement>();

        /// <summary>Students. Only filled if they were requested.</summary>
        public IReadOnlyList<TimetableElement> Students { get; init; } = Array.Empty<TimetableElement>();

        /// <summary>Subjects.</summary>
        public IReadOnlyList<TimetableSubject> Subjects { get; init; } = Array.Empty<TimetableSubject>();

        /// <summary>Teachers.</summary>
        public IReadOnlyList<TimetableElement> Teachers { get; init; } = Array.Empty<TimetableElement>();

        /// <summary>Returns the school classes that currently belong to a period. Removed ones are left out.</summary>
        /// <param name="period">Period of the same timetable.</param>
        /// <returns>The school classes.</returns>
        public IReadOnlyList<TimetableElement> GetClasses(Period period) => Find(Classes, period.Classes);

        /// <summary>Returns the departments that currently belong to a period. Removed ones are left out.</summary>
        /// <param name="period">Period of the same timetable.</param>
        /// <returns>The departments.</returns>
        public IReadOnlyList<TimetableElement> GetDepartments(Period period) => Find(Departments, period.Departments);

        /// <summary>Returns the rooms that currently belong to a period. Removed ones are left out.</summary>
        /// <param name="period">Period of the same timetable.</param>
        /// <returns>The rooms.</returns>
        public IReadOnlyList<TimetableElement> GetRooms(Period period) => Find(Rooms, period.Rooms);

        /// <summary>Returns the student groups that currently belong to a period. Removed ones are left out.</summary>
        /// <param name="period">Period of the same timetable.</param>
        /// <returns>The student groups.</returns>
        public IReadOnlyList<TimetableElement> GetStudentGroups(Period period) => Find(StudentGroups, period.StudentGroups);

        /// <summary>Returns the students that currently belong to a period. Removed ones are left out.</summary>
        /// <param name="period">Period of the same timetable.</param>
        /// <returns>The students.</returns>
        public IReadOnlyList<TimetableElement> GetStudents(Period period) => Find(Students, period.Students);

        /// <summary>Returns the subjects that currently belong to a period. Removed ones are left out.</summary>
        /// <param name="period">Period of the same timetable.</param>
        /// <returns>The subjects.</returns>
        public IReadOnlyList<TimetableSubject> GetSubjects(Period period) => Find(Subjects, period.Subjects);

        /// <summary>Returns the teachers that currently belong to a period. Removed ones are left out.</summary>
        /// <param name="period">Period of the same timetable.</param>
        /// <returns>The teachers.</returns>
        public IReadOnlyList<TimetableElement> GetTeachers(Period period) => Find(Teachers, period.Teachers);

        private static IReadOnlyList<T> Find<T>(IReadOnlyList<T> elements, IReadOnlyList<PeriodResource> resources) where T : TimetableElement
            => resources.Where(r => r.Status != EResourceStatus.Removed)
                .SelectMany(r => elements.Where(e => e.Id == r.Id).Take(1))
                .ToArray();
    }
}
