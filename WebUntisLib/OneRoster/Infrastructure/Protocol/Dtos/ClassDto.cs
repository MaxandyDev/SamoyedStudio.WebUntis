namespace WebUntis.OneRoster.Infrastructure.Protocol.Dtos
{
    internal sealed class ClassDto : EntityDto
    {
        public string? Title { get; init; }
        public string? ClassCode { get; init; }
        public string? ClassType { get; init; }
        public string? Location { get; init; }
        public List<string?>? Grades { get; init; }
        public List<string?>? Subjects { get; init; }
        public List<string?>? SubjectCodes { get; init; }
        public List<string?>? Periods { get; init; }
        public ReferenceDto? Course { get; init; }
        public ReferenceDto? School { get; init; }
        public List<ReferenceDto?>? Terms { get; init; }
    }
}
