namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>File that is attached to a message.</summary>
    public sealed record MessageAttachment
    {
        /// <summary>File name without path.</summary>
        public required string FileName { get; init; }

        /// <summary>Content of the file.</summary>
        public required byte[] Content { get; init; }

        /// <summary>Kind of content, e.g. "application/pdf".</summary>
        public string ContentType { get; init; } = "application/octet-stream";
    }
}
