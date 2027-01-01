using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Entities.Messages;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>
    /// Messages in WebUntis. Your application appears as sender. The API cannot read messages. Sending is never repeated
    /// automatically, so that nobody receives a message twice.
    /// </summary>
    public interface IMessageArea
    {
        /// <summary>Sends a message. It is an error if it does not reach any of the recipients.</summary>
        /// <param name="message">Message.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>Number of recipients and problems with single recipients.</returns>
        Task<MessageResult> SendAsync(MessageInput message, CancellationToken ct = default);
    }
}
