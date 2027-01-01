namespace WebUntis.OneRoster.Infrastructure.Protocol.Dtos
{
    internal sealed class OrganizationDto : EntityDto
    {
        public string? Name { get; init; }
        public string? Type { get; init; }
        public string? Identifier { get; init; }
        public ReferenceDto? Parent { get; init; }
        public List<ReferenceDto?>? Children { get; init; }
    }
}
