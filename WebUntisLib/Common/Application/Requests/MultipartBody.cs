namespace WebUntis.Common.Application.Requests
{
    /// <summary>Content that consists of JSON and files.</summary>
    /// <param name="JsonName">Name of the part with the JSON.</param>
    /// <param name="Json">Object to send as JSON.</param>
    /// <param name="FilesName">Name of the parts with the files.</param>
    /// <param name="Files">Files to send.</param>
    internal sealed record MultipartBody(string JsonName, object Json, string FilesName, IReadOnlyList<MultipartFile> Files);

    /// <summary>File as part of a request.</summary>
    /// <param name="Name">File name without path.</param>
    /// <param name="ContentType">Kind of content, e.g. "application/pdf".</param>
    /// <param name="Content">Content of the file.</param>
    internal sealed record MultipartFile(string Name, string ContentType, byte[] Content);
}
