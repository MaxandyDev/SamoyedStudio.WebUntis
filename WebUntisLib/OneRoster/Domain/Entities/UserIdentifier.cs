namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>Additional id of a user.</summary>
    public sealed class UserIdentifier
    {
        /// <summary>Kind of the id, see <see cref="UserIdentifierTypes"/>.</summary>
        public string Type { get; init; } = "";

        /// <summary>The id.</summary>
        public string Identifier { get; init; } = "";
    }
}
