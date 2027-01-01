using WebUntis.Common.Application.Interfaces;

namespace WebUntis.Common.Application.Diagnostics
{
    /// <summary>Runs API calls of a client with its error mode: throw or log.</summary>
    internal sealed class ApiExecutor
    {
        private readonly ClientDiagnostics _diagnostics;

        public IRestClient Rest { get; }

        public ApiExecutor(IRestClient rest, ClientDiagnostics diagnostics)
        {
            Rest = rest;
            _diagnostics = diagnostics;
        }

        /// <summary>Returns the result, or the default value if an error was logged instead of thrown.</summary>
        public async Task<TResult> ExecuteAsync<TResult>(string message, Func<IRestClient, Task<TResult>> call)
        {
            try
            {
                _diagnostics.LogCall(message);
                return await call(Rest).ConfigureAwait(false);
            }
            catch (Exception ex) when (ClientDiagnostics.CanHandle(ex))
            {
                return _diagnostics.Handle<TResult>(ex);
            }
        }

        /// <summary>Returns true on success, or false if an error was logged instead of thrown.</summary>
        public Task<bool> ExecuteAsync(string message, Func<IRestClient, Task> call)
            => ExecuteAsync(message, async rest =>
            {
                await call(rest).ConfigureAwait(false);
                return true;
            });
    }
}
