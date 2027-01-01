namespace WebUntis.Common.Application.Queries
{
    /// <summary>Reads all pages of a list.</summary>
    internal static class PageReader
    {
        /// <summary>
        /// Loads pages until one contains fewer entries than requested. This is how the APIs mark the last page;
        /// they do not send a total number. More entries than requested mean that the server ignores the limit
        /// and has already sent everything.
        /// </summary>
        /// <exception cref="InvalidOperationException">The server sends the same page again and again.</exception>
        public static async Task<List<T>> ReadAllAsync<T>(ListQuery query, Func<T, string> getId, Func<ListQuery, Task<List<T>>> loadPage)
        {
            var all = new List<T>();
            string? previousId = null;

            while (true)
            {
                List<T> page = await loadPage(query).ConfigureAwait(false);

                if (page.Count > 0)
                {
                    string id = getId(page[0]);
                    if (id.Length > 0 && id == previousId)
                        throw new InvalidOperationException("The server ignores the offset and repeats the same page.");
                    previousId = id;
                }

                all.AddRange(page);
                if (page.Count != query.Limit)
                    return all;

                query = query with { Offset = query.Offset + query.Limit };
            }
        }
    }
}
