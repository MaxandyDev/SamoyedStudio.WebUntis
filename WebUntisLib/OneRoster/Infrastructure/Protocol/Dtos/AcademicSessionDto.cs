namespace WebUntis.OneRoster.Infrastructure.Protocol.Dtos
{
    internal sealed class AcademicSessionDto : EntityDto
    {
        public string? Title { get; init; }
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
        public string? Type { get; init; }
        public string? SchoolYear { get; init; }
        public ReferenceDto? Parent { get; init; }
        public List<ReferenceDto?>? Children { get; init; }
    }
}
