using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.Notifications
{
    /// <summary>Recipient who does not receive a push notification.</summary>
    public sealed class RecipientFailure
    {
        /// <summary>Unique id of the user.</summary>
        public string UserUuid { get; init; } = "";

        /// <summary>Reason.</summary>
        public ERecipientFailureReason Reason { get; init; }
    }
}
