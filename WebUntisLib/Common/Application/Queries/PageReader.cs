namespace WebUntis.Common.Application.Queries
{
    /// <summary>Reads all pages of a list.</summary>
    internal static class PageReader
    {
        /// <summary>
        /// Loads pages until one contains fewer entries than requested. This is how the APIs mark the last page;
        /// they do not send a total number.
        /// </summary>
        public static async Task<List<T>> ReadAllAsync<T>(ListQuery query, Func<ListQuery, Task<List<T>>> loadPage)
        {
            var all = new List<T>();
            List<T> page;

            do
            {
                page = await loadPage(query).ConfigureAwait(false);
                all.AddRange(page);
                query = query with { Offset = query.Offset + query.Limit };
            }
            while (page.Count >= query.Limit);

            return all;
        }
    }
}
