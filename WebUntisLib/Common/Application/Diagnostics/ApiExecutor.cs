namespace WebUntis.Common.Application.Diagnostics
{
    /// <summary>Runs API calls of a client with its error mode: throw or log.</summary>
    internal sealed class ApiExecutor
    {
        private readonly ClientDiagnostics _diagnostics;

        public ApiExecutor(ClientDiagnostics diagnostics)
        {
            _diagnostics = diagnostics;
        }

        /// <summary>Returns the result, or the default value if an error was logged instead of thrown.</summary>
        public async Task<TResult> QueryAsync<TResult>(string message, Func<Task<TResult>> call)
        {
            try
            {
                _diagnostics.LogCall(message);
                return await call().ConfigureAwait(false);
            }
            catch (Exception ex) when (ClientDiagnostics.CanHandle(ex))
            {
                return _diagnostics.Handle<TResult>(ex);
            }
        }

        /// <summary>Returns true on success, or false if an error was logged instead of thrown.</summary>
        public Task<bool> CommandAsync(string message, Func<Task> call)
            => QueryAsync(message, async () =>
            {
                await call().ConfigureAwait(false);
                return true;
            });
    }
}
