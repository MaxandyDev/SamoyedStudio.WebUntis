namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Push notification to mobile devices.</summary>
    public sealed record NotificationInput
    {
        /// <summary>Id of the notification in your application.</summary>
        public required string ExternalId { get; init; }

        /// <summary>Category that your application defines, e.g. "news.published", at most 50 characters.</summary>
        public required string Category { get; init; }

        /// <summary>Title, at most 255 characters.</summary>
        public required string Subject { get; init; }

        /// <summary>Text, at most 500 characters.</summary>
        public required string Body { get; init; }

        /// <summary>Unique ids of the recipients, see <see cref="Domain.Entities.Users.User.ExternUuid"/>. At most 5000.</summary>
        public required IReadOnlyList<string> RecipientUserUuids { get; init; }

        /// <summary>Common id of several requests if there are more than 5000 recipients, or null.</summary>
        public string? CorrelationId { get; init; }

        /// <summary>Action when the user touches the notification, or null.</summary>
        public NotificationAction? Action { get; init; }

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type and id.</returns>
        public override string ToString() => $"{nameof(NotificationInput)} {ExternalId}";
    }
}
