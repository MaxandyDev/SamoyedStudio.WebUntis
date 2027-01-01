namespace WebUntis.Common.Application.Interfaces
{
    /// <summary>Provides the access token for API requests.</summary>
    internal interface IAccessTokenProvider
    {
        /// <summary>Returns a valid token and requests a new one only if necessary.</summary>
        Task<string> GetTokenAsync(CancellationToken ct);

        /// <summary>Discards a token that the server has rejected.</summary>
        void Invalidate(string token);
    }
}
