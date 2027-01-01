using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Entities.Notifications;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>
    /// Push notifications to mobile devices. Sending is never repeated automatically, so that nobody receives a notification
    /// twice. It is an error if there is no valid recipient.
    /// </summary>
    public interface INotificationArea
    {
        /// <summary>Sends a normal push notification. Requires the right NOTIFICATION_API_WRITE.</summary>
        /// <param name="notification">Notification.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Result including the recipients who do not receive the notification.</returns>
        Task<NotificationResult> SendAsync(NotificationInput notification, CancellationToken ct = default);

        /// <summary>
        /// Sends an EMERGENCY notification with high priority, e.g. for an evacuation. Never use it for tests with real users.
        /// Requires the right NOTIFICATION_API_EMERGENCY_WRITE.
        /// </summary>
        /// <param name="notification">Notification.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Result including the recipients who do not receive the notification.</returns>
        Task<NotificationResult> SendEmergencyAsync(NotificationInput notification, CancellationToken ct = default);
    }
}
