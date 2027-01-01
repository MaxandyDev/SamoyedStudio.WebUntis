namespace WebUntis.Platform.Domain.Entities.Messages
{
    /// <summary>Number of recipients of a message.</summary>
    public sealed class MessageReceipt
    {
        /// <summary>Number of users who received the message.</summary>
        public int NumberOfRecipients { get; init; }
    }
}
