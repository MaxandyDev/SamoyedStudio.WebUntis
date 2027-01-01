namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Information about the request and the school year.</summary>
    public sealed class TimetableHeader
    {
        /// <summary>Time at which the server created the response.</summary>
        public DateTime? Created { get; init; }

        /// <summary>User who made the request.</summary>
        public string? User { get; init; }

        /// <summary>School.</summary>
        public TimetableSchool? School { get; init; }

        /// <summary>First day of the school year.</summary>
        public DateOnly? SchoolYearStart { get; init; }

        /// <summary>Last day of the school year.</summary>
        public DateOnly? SchoolYearEnd { get; init; }

        /// <summary>Filter that the server applied.</summary>
        public TimetableFilter? Filter { get; init; }
    }
}
