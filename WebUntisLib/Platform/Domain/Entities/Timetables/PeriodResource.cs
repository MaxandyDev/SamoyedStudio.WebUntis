using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Link from a period to a teacher, room or other element.</summary>
    public sealed class PeriodResource
    {
        /// <summary>Id of the element in <see cref="TimetableMasterData"/>.</summary>
        public long Id { get; init; }

        /// <summary>State of the element in this period.</summary>
        public EResourceStatus Status { get; init; }
    }
}
