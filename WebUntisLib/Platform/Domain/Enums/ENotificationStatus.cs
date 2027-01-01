namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>Result of a push notification.</summary>
    public enum ENotificationStatus
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>All recipients are valid. This does not guarantee the delivery to the devices.</summary>
        Accepted,

        /// <summary>Some recipients are not valid, the others receive the notification.</summary>
        PartiallyAccepted,

        /// <summary>There was no valid recipient.</summary>
        NoValidRecipientUserFound
    }
}
