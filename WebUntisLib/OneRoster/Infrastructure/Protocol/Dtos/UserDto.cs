namespace WebUntis.OneRoster.Infrastructure.Protocol.Dtos
{
    internal sealed class UserDto : EntityDto
    {
        public string? Username { get; init; }
        public List<UserIdDto?>? UserIds { get; init; }
        public bool? EnabledUser { get; init; }
        public string? GivenName { get; init; }
        public string? MiddleName { get; init; }
        public string? FamilyName { get; init; }
        public string? Role { get; init; }
        public string? Identifier { get; init; }
        public string? Email { get; init; }
        public string? Sms { get; init; }
        public string? Phone { get; init; }
        public List<ReferenceDto?>? Agents { get; init; }
        public List<ReferenceDto?>? Orgs { get; init; }
        public List<string?>? Grades { get; init; }
    }
}
