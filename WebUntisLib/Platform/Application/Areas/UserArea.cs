using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Interfaces;
using WebUntis.Platform.Domain.Entities.Users;

namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Default implementation of <see cref="IUserArea"/>.</summary>
    internal sealed class UserArea : EditableArea<User, UserInput>, IUserArea
    {
        public UserArea(ApiExecutor executor, IRestClient rest)
            : base(executor, rest, PlatformPath.V1("users"), "users", u => u.ExternUuid,
                new EditRules<UserInput>(u => u.ExternUuid != null, u => !string.IsNullOrWhiteSpace(u.ExternUuid), "ExternUuid"))
        {
        }

        public Task<List<User>> CreateAsync(IEnumerable<UserInput> items, bool sendPasswords, CancellationToken ct = default)
            => CreateAsync(items, request => request.With("sendpasswords", sendPasswords ? "true" : "false"), ct);
    }
}
