namespace WebUntis.Platform.Domain.Entities.Messages
{
    /// <summary>Problems with the recipients of a message.</summary>
    public sealed class MessageProblem
    {
        /// <summary>Summary.</summary>
        public string? Message { get; init; }

        /// <summary>Single problems.</summary>
        public IReadOnlyList<string> Details { get; init; } = Array.Empty<string>();
    }
}
