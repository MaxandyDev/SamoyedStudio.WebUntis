using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Action when the user touches a push notification.</summary>
    public sealed record NotificationAction
    {
        /// <summary>Kind of action.</summary>
        public ENotificationAction Type { get; init; } = ENotificationAction.OpenPlatformApplication;

        /// <summary>Path inside your application, e.g. "/news/42", or null.</summary>
        public string? Path { get; init; }
    }
}
