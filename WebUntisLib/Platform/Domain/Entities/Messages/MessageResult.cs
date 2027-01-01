namespace WebUntis.Platform.Domain.Entities.Messages
{
    /// <summary>Result of sending a message. The message may not have reached every recipient.</summary>
    public sealed class MessageResult
    {
        /// <summary>Number of recipients.</summary>
        public MessageReceipt? Data { get; init; }

        /// <summary>Problems with single recipients, or null.</summary>
        public MessageProblem? Error { get; init; }

        /// <summary>Number of users who received the message.</summary>
        public int NumberOfRecipients => Data?.NumberOfRecipients ?? 0;

        /// <summary>Shows whether the message did not reach all recipients.</summary>
        public bool HasProblems => Error != null;
    }
}
