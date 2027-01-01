namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Rules for recipients of messages and push notifications.</summary>
    internal static class RecipientRules
    {
        /// <summary>Returns the recipients without duplicates.</summary>
        public static string[] Check(IReadOnlyList<string> recipients, int maximum = int.MaxValue)
        {
            ArgumentNullException.ThrowIfNull(recipients);

            string[] list = recipients.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (list.Length == 0 || list.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("At least one recipient is required, and none may be empty.");
            if (list.Length > maximum)
                throw new ArgumentException($"At most {maximum} recipients are possible. Send several requests with the same CorrelationId.");

            return list;
        }
    }
}
