namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>School of a timetable.</summary>
    public sealed class TimetableSchool
    {
        /// <summary>Id of the school (tenant).</summary>
        public string? TenantId { get; init; }

        /// <summary>Name of the school.</summary>
        public string? Name { get; init; }
    }
}
