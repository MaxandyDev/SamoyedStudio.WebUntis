namespace WebUntis.Platform.Application.Areas
{
    /// <summary>Addresses of the Platform APIs. Each API has its own version.</summary>
    internal static class PlatformPath
    {
        private const string Base = "WebUntis/api/rest/extern/";

        public static string V1(string resource) => $"{Base}v1/{resource}";

        public static string V2(string resource) => $"{Base}v2/{resource}";

        public static string V3(string resource) => $"{Base}v3/{resource}";
    }
}
