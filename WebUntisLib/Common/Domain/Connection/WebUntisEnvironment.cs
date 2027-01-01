namespace WebUntis.Common.Domain.Connection
{
    /// <summary>Server environment of the OneRoster and Platform APIs. Both have separate data and separate credentials.</summary>
    public sealed class WebUntisEnvironment
    {
        /// <summary>Test environment with synthetic data. Use it for development.</summary>
        public static WebUntisEnvironment Integration { get; } = new("Integration", new Uri("https://api.integration.webuntis.dev/"));

        /// <summary>Live data of real schools. Write access changes real data.</summary>
        public static WebUntisEnvironment Production { get; } = new("Production", new Uri("https://api.webuntis.com/"));

        /// <summary>Name of the environment.</summary>
        public string Name { get; }

        /// <summary>Address of the API gateway.</summary>
        public Uri BaseUrl { get; }

        private WebUntisEnvironment(string name, Uri baseUrl)
        {
            Name = name;
            BaseUrl = baseUrl;
        }

        /// <summary>Creates an environment with its own address, e.g. for a local test server.</summary>
        /// <param name="name">Name of the environment.</param>
        /// <param name="baseUrl">Address. HTTPS is required except for the local computer, because credentials are transferred.</param>
        /// <returns>The new environment.</returns>
        /// <exception cref="ArgumentException">The address is not absolute or not encrypted.</exception>
        public static WebUntisEnvironment Custom(string name, Uri baseUrl)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(baseUrl);

            if (!baseUrl.IsAbsoluteUri || (baseUrl.Scheme != Uri.UriSchemeHttps && !(baseUrl.Scheme == Uri.UriSchemeHttp && baseUrl.IsLoopback)))
                throw new ArgumentException("The address must be absolute and use HTTPS.", nameof(baseUrl));

            return new WebUntisEnvironment(name, new Uri(baseUrl.GetLeftPart(UriPartial.Path).TrimEnd('/') + "/"));
        }

        /// <summary>Returns the name of the environment.</summary>
        /// <returns>The name.</returns>
        public override string ToString() => Name;
    }
}
