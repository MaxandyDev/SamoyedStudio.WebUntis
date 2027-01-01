using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WebUntis.Common.Application.Requests;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>Converts the content of a request to the format for HTTP.</summary>
    internal static class RequestContent
    {
        public static HttpContent? Create(object? body) => body switch
        {
            null => null,
            MultipartBody multipart => CreateMultipart(multipart),
            _ => CreateJson(body)
        };

        private static StringContent CreateJson(object body)
            => new(JsonSerializer.Serialize(body, body.GetType(), RestJson.Options), Encoding.UTF8, "application/json");

        private static MultipartFormDataContent CreateMultipart(MultipartBody body)
        {
            // Names are quoted, because not every server accepts them without quotes.
            var content = new MultipartFormDataContent { { CreateJson(body.Json), $"\"{body.JsonName}\"" } };

            foreach (MultipartFile file in body.Files)
            {
                var part = new ByteArrayContent(file.Content);
                part.Headers.ContentType = MediaTypeHeaderValue.Parse(file.ContentType);
                part.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = $"\"{body.FilesName}\"",
                    FileName = file.Name,
                    FileNameStar = file.Name
                };
                content.Add(part);
            }

            return content;
        }
    }
}
