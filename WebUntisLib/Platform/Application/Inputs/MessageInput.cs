namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Message to users of WebUntis.</summary>
    public sealed record MessageInput
    {
        /// <summary>Subject, at most 255 characters.</summary>
        public required string Subject { get; init; }

        /// <summary>Unique ids of the recipients, see <see cref="Domain.Entities.Users.User.ExternUuid"/>.</summary>
        public required IReadOnlyList<string> RecipientUserUuids { get; init; }

        /// <summary>Text, at most 16000 characters. Can contain Markdown, e.g. links.</summary>
        public string? Content { get; init; }

        /// <summary>true asks every recipient to confirm the message.</summary>
        public bool RequestConfirmation { get; init; }

        /// <summary>true prevents replies.</summary>
        public bool ForbidReply { get; init; }

        /// <summary>false does not send a push notification. The message still arrives in the inbox. Default: true.</summary>
        public bool SendPushNotification { get; init; } = true;

        /// <summary>Files. The whole request must not be larger than 10 MB.</summary>
        public IReadOnlyList<MessageAttachment> Attachments { get; init; } = Array.Empty<MessageAttachment>();

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type.</returns>
        public override string ToString() => nameof(MessageInput);
    }
}
