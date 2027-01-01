using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Notifications
{
    /// <summary>Result of a push notification.</summary>
    public sealed class NotificationResult
    {
        /// <summary>Id of the notification in your application.</summary>
        public string ExternalId { get; init; } = "";

        /// <summary>Common id of several requests, or null.</summary>
        public string? CorrelationId { get; init; }

        /// <summary>Result.</summary>
        public ENotificationStatus Status { get; init; }

        /// <summary>Recipients who do not receive the notification.</summary>
        public IReadOnlyList<RecipientFailure> RecipientFailures { get; init; } = Array.Empty<RecipientFailure>();

        /// <summary>Time of acceptance. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? AcceptedAt { get; init; }
    }
}
