using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Messages;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="IMessageArea"/>.</summary>
    internal sealed class MessageArea : IMessageArea
    {
        private readonly ApiExecutor _executor;
        private readonly IRestClient _rest;

        public MessageArea(ApiExecutor executor, IRestClient rest)
        {
            _executor = executor;
            _rest = rest;
        }

        public Task<MessageResult> SendAsync(MessageInput message, CancellationToken ct = default)
            => _executor.QueryAsync("Platform: message", () =>
            {
                ArgumentNullException.ThrowIfNull(message);
                TextRules.CheckRequired(message.Subject, 255, nameof(message.Subject));
                TextRules.CheckOptional(message.Content, 16000, nameof(message.Content));

                var json = new
                {
                    message.Subject,
                    message.Content,
                    RecipientUserUuids = RecipientRules.Check(message.RecipientUserUuids),
                    message.RequestConfirmation,
                    message.ForbidReply,
                    message.SendPushNotification
                };
                MultipartFile[] files = message.Attachments.Select(a => new MultipartFile(a.FileName, a.ContentType, a.Content)).ToArray();

                return _rest.SendAsync<MessageResult>(ApiRequest.Post(PlatformPath.V1("messages"),
                    new MultipartBody("request", json, "attachments", files)), ct);
            });
    }
}
