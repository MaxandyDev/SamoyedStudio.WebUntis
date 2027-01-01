using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Notifications;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="INotificationArea"/>.</summary>
    internal sealed class NotificationArea : INotificationArea
    {
        private const int MaximumRecipients = 5000;

        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public NotificationArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<NotificationResult> SendAsync(NotificationInput notification, CancellationToken ct = default)
            => SendAsync("notifications", notification, ct);

        public Task<NotificationResult> SendEmergencyAsync(NotificationInput notification, CancellationToken ct = default)
            => SendAsync("emergency-notifications", notification, ct);

        private Task<NotificationResult> SendAsync(string resource, NotificationInput notification, CancellationToken ct)
            => _executor.QueryAsync($"Platform: {resource}", () =>
            {
                ArgumentNullException.ThrowIfNull(notification);
                TextRules.CheckRequired(notification.ExternalId, int.MaxValue, nameof(notification.ExternalId));
                TextRules.CheckRequired(notification.Category, 50, nameof(notification.Category));
                TextRules.CheckRequired(notification.Subject, 255, nameof(notification.Subject));
                TextRules.CheckRequired(notification.Body, 500, nameof(notification.Body));
                string[] recipients = RecipientRules.Check(notification.RecipientUserUuids, MaximumRecipients);

                return _rest.SendAsync<NotificationResult>(ApiRequest.Post(PlatformPath.V1(resource),
                    notification with { RecipientUserUuids = recipients }), ct);
            });
    }
}
