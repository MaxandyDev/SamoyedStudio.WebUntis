namespace WebUntis.Common.Application.Queries
{
    /// <summary>Selection, order and page of a list method.</summary>
    public sealed record ListQuery
    {
        /// <summary>Limits the result to matching entries. Null returns all entries.</summary>
        public ApiFilter? Filter { get; init; }

        /// <summary>Name of the field to sort by. Null uses the default order of the server.</summary>
        public string? SortBy { get; init; }

        /// <summary>true sorts in descending order. Only used together with <see cref="SortBy"/>.</summary>
        public bool Descending { get; init; }

        /// <summary>Maximum number of entries per page. Default: 100. Must be greater than 0.</summary>
        public int Limit { get; init; } = 100;

        /// <summary>Number of entries to skip. Default: 0.</summary>
        public int Offset { get; init; }

        internal IEnumerable<KeyValuePair<string, string>> ToParameters()
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Limit);
            ArgumentOutOfRangeException.ThrowIfNegative(Offset);

            yield return new("limit", Limit.ToString(System.Globalization.CultureInfo.InvariantCulture));
            yield return new("offset", Offset.ToString(System.Globalization.CultureInfo.InvariantCulture));

            if (!string.IsNullOrWhiteSpace(SortBy))
            {
                yield return new("sort", SortBy);
                yield return new("orderBy", Descending ? "desc" : "asc");
            }

            if (Filter != null)
                yield return new("filter", Filter.ToString());
        }
    }
}
