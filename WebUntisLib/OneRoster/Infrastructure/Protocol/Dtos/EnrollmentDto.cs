namespace WebUntis.OneRoster.Infrastructure.Protocol.Dtos
{
    internal sealed class EnrollmentDto : EntityDto
    {
        public ReferenceDto? User { get; init; }
        public ReferenceDto? Class { get; init; }
        public ReferenceDto? School { get; init; }
        public string? Role { get; init; }
        public bool? Primary { get; init; }
        public DateOnly? BeginDate { get; init; }
        public DateOnly? EndDate { get; init; }
    }
}
