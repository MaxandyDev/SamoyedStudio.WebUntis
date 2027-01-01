using WebUntis.Platform.Domain.Entities.Common;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Link to an existing entry, e.g. a room. One of the values is sufficient; the server checks them in the order given here.</summary>
    public sealed record Reference
    {
        /// <summary>Internal WebUntis id.</summary>
        public long? Id { get; init; }

        /// <summary>External id.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Short name.</summary>
        public string? ShortName { get; init; }

        /// <summary>Creates a link with the internal id.</summary>
        /// <param name="id">Internal WebUntis id.</param>
        /// <returns>The link.</returns>
        public static Reference ById(long id) => new() { Id = id };

        /// <summary>Creates a link with the external id.</summary>
        /// <param name="externKey">External id.</param>
        /// <returns>The link.</returns>
        public static Reference ByExternKey(string externKey) => new() { ExternKey = externKey };

        /// <summary>Creates a link with the short name.</summary>
        /// <param name="shortName">Short name.</param>
        /// <returns>The link.</returns>
        public static Reference ByShortName(string shortName) => new() { ShortName = shortName };

        internal static Reference? From(MasterDataReference? reference) => reference == null ? null : ById(reference.Id);
    }
}
