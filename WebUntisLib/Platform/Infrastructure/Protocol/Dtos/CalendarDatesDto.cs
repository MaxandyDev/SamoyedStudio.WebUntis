namespace WebUntis.Platform.Infrastructure.Protocol.Dtos
{
    internal sealed class CalendarDatesDto
    {
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
        public string? StartTime { get; init; }
        public string? EndTime { get; init; }
    }
}
