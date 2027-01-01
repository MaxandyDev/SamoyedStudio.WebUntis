using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Entities.Users;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>User accounts.</summary>
    public interface IUserArea : IEditableArea<User, UserInput>
    {
        /// <summary>
        /// Creates users and defines whether the administrator receives a message with the passwords. The method without this
        /// parameter uses the default setting of the server, which sends the message.
        /// </summary>
        /// <param name="items">New users, at least one.</param>
        /// <param name="sendPasswords">false does not send a message with the passwords.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The created users.</returns>
        Task<List<User>> CreateAsync(IEnumerable<UserInput> items, bool sendPasswords, CancellationToken ct = default);
    }
}
