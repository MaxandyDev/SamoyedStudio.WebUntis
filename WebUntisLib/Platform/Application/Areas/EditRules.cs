namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Rules that an input has to fulfill before it is sent.</summary>
    /// <param name="HasServerId">Shows whether the input contains an id that the server has assigned.</param>
    /// <param name="IsIdentifiable">Shows whether the server can find the existing entry.</param>
    /// <param name="IdentifyingValues">Names of the values that identify an entry, for error messages.</param>
    internal sealed record EditRules<TInput>(Func<TInput, bool> HasServerId, Func<TInput, bool> IsIdentifiable, string IdentifyingValues)
    {
        public TInput[] CheckNew(IEnumerable<TInput> items)
        {
            TInput[] list = CheckList(items);

            // Otherwise a mix-up of creating and updating could result in duplicate entries.
            if (list.Any(HasServerId))
                throw new ArgumentException("New entries must not have an id. Use UpdateAsync for existing entries.", nameof(items));

            return list;
        }

        public TInput[] CheckExisting(IEnumerable<TInput> items)
        {
            TInput[] list = CheckList(items);

            if (!list.All(IsIdentifiable))
                throw new ArgumentException($"Each entry needs one of these values: {IdentifyingValues}.", nameof(items));

            return list;
        }

        private static TInput[] CheckList(IEnumerable<TInput> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            TInput[] list = items.ToArray();
            if (list.Length == 0 || list.Any(item => item == null))
                throw new ArgumentException("At least one entry is required, and none may be null.", nameof(items));

            return list;
        }
    }
}
