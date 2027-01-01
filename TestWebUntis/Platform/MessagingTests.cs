using System.Net;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Enums;
using WebUntis.Tests.Platform.Support;

namespace WebUntis.Tests.Platform
{
    public class MessagingTests
    {
        private static readonly MessageInput Message = new() { Subject = "s", RecipientUserUuids = new[] { "u1" } };

        private static readonly NotificationInput Notification = new()
        {
            ExternalId = "n1", Category = "news", Subject = "s", Body = "b", RecipientUserUuids = new[] { "u1" }
        };

        [Fact]
        public async Task Message_IsSentAsMultipart()
        {
            using var api = new PlatformFixture("""{"data":{"numberOfRecipients":2}}""");

            var result = await api.Client.Messages.SendAsync(Message with
            {
                Content = "text", RecipientUserUuids = new[] { "u1", "u2", "u1" }, RequestConfirmation = true, ForbidReply = true, SendPushNotification = false,
                Attachments = new[] { new MessageAttachment { FileName = "Plan ä.txt", ContentType = "text/plain", Content = "FILE"u8.ToArray() } }
            });

            Assert.Equal(2, result.NumberOfRecipients);
            Assert.False(result.HasProblems);
            Assert.Equal("multipart/form-data", api.Server.LastCall.ContentType);

            string[] parts = api.Server.LastCall.Body.Split("\r\n--");
            Assert.Contains("name=\"request\"", parts[0]);
            Assert.Contains("Content-Type: application/json", parts[0]);
            Assert.EndsWith("""{"subject":"s","content":"text","recipientUserUuids":["u1","u2"],"requestConfirmation":true,"forbidReply":true,"sendPushNotification":false}""", parts[0]);
            Assert.Contains("name=\"attachments\"", parts[1]);
            Assert.Contains("filename*=utf-8''Plan%20%C3%A4.txt", parts[1]);
            Assert.Contains("Content-Type: text/plain", parts[1]);
            Assert.EndsWith("FILE", parts[1]);
        }

        [Fact]
        public async Task Message_Defaults()
        {
            using var api = new PlatformFixture("""{"data":{"numberOfRecipients":1}}""");

            await api.Client.Messages.SendAsync(Message);

            Assert.Contains("""{"subject":"s","recipientUserUuids":["u1"],"requestConfirmation":false,"forbidReply":false,"sendPushNotification":true}""", api.Server.LastCall.Body);
        }

        [Fact]
        public async Task Message_PartialSuccess_IsReported()
        {
            using var api = new PlatformFixture(PlatformCalls.Find("message").Response);

            var result = await api.Client.Messages.SendAsync(Message);

            Assert.True(result.HasProblems);
            Assert.Equal(new[] { "a", "b" }, result.Error.Details);
        }

        [Fact]
        public async Task Message_WithoutValidRecipient_Throws()
        {
            using var api = new PlatformFixture();
            api.Server.Respond("""{"error":{"message":"Validation Failed","details":["inactive"]}}""", HttpStatusCode.UnprocessableEntity);

            var ex = await Assert.ThrowsAsync<WebUntisApiException>(() => api.Client.Messages.SendAsync(Message));

            Assert.Contains("inactive", ex.Message);
        }

        [Fact]
        public async Task Message_Invalid_IsRejectedBeforeSending()
        {
            using var api = new PlatformFixture();
            MessageInput[] invalid =
            {
                null, Message with { Subject = "" }, Message with { Subject = new string('x', 256) }, Message with { Content = new string('x', 16001) },
                Message with { RecipientUserUuids = null }, Message with { RecipientUserUuids = Array.Empty<string>() }, Message with { RecipientUserUuids = new[] { "u1", "" } }
            };

            foreach (MessageInput item in invalid)
                await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.Messages.SendAsync(item));
            Assert.Empty(api.Server.TokenCalls);
        }

        [Fact]
        public async Task Notification_OptionalFields()
        {
            using var api = new PlatformFixture(PlatformCalls.Find("notification").Response);

            var result = await api.Client.Notifications.SendAsync(Notification with { CorrelationId = "c", Action = new NotificationAction { Path = "/news/1" } });

            Assert.EndsWith(""","recipientUserUuids":["u1"],"correlationId":"c","action":{"type":"OPEN_PLATFORM_APPLICATION","path":"/news/1"}}""", api.Server.LastCall.Body);
            Assert.Equal(ENotificationStatus.PartiallyAccepted, result.Status);
            Assert.Equal(ERecipientFailureReason.NotActive, Assert.Single(result.RecipientFailures).Reason);
        }

        [Fact]
        public async Task Notification_NormalOneIsNeverAnEmergency()
        {
            using var api = new PlatformFixture(PlatformCalls.Find("notification").Response);

            await api.Client.Notifications.SendAsync(Notification);

            Assert.DoesNotContain("emergency", api.Server.LastCall.Url);
        }

        [Fact]
        public async Task Notification_Invalid_IsRejectedBeforeSending()
        {
            using var api = new PlatformFixture();
            NotificationInput[] invalid =
            {
                null, Notification with { ExternalId = "" }, Notification with { Category = "" }, Notification with { Category = new string('x', 51) },
                Notification with { Subject = new string('x', 256) }, Notification with { Body = new string('x', 501) }, Notification with { Body = " " },
                Notification with { RecipientUserUuids = Array.Empty<string>() },
                Notification with { RecipientUserUuids = Enumerable.Range(0, 5001).Select(i => $"u{i}").ToArray() }
            };

            foreach (NotificationInput item in invalid)
            {
                await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.Notifications.SendAsync(item));
                await Assert.ThrowsAnyAsync<ArgumentException>(() => api.Client.Notifications.SendEmergencyAsync(item));
            }
            Assert.Empty(api.Server.TokenCalls);
        }

        [Fact]
        public void Texts_ContainNoContent()
        {
            Assert.DoesNotContain("Secret", (Message with { Subject = "Secret" }).ToString());
            Assert.DoesNotContain("Secret", (Notification with { Subject = "Secret" }).ToString());
        }
    }
}
