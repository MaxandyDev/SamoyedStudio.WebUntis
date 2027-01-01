namespace WebUntis.Common.Application.Requests
{
    /// <summary>
    /// Checks texts before they are sent. Used where the server does not explain what is wrong.
    /// </summary>
    internal static class TextRules
    {
        public static void CheckRequired(string? text, int maximumLength, string name)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException($"{name} must not be empty.");

            CheckOptional(text, maximumLength, name);
        }

        public static void CheckOptional(string? text, int maximumLength, string name)
        {
            if (text?.Length > maximumLength)
                throw new ArgumentException($"{name} must not be longer than {maximumLength} characters, but has {text.Length}.");
        }
    }
}
