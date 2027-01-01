namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>Reason why a recipient does not receive a push notification.</summary>
    public enum ERecipientFailureReason
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>The user does not exist.</summary>
        NotFound,

        /// <summary>The user is not active.</summary>
        NotActive,

        /// <summary>The id is not valid.</summary>
        InvalidUuid
    }
}
