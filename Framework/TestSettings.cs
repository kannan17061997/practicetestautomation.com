namespace PlaywrightTests.Framework;

public static class TestSettings
{
    private const string DefaultBaseUrl = "https://practicetestautomation.com/";

    public static string BaseUrl
    {
        get
        {
            var value = Environment.GetEnvironmentVariable("PLAYWRIGHT_BASE_URL");
            var baseUrl = string.IsNullOrWhiteSpace(value) ? DefaultBaseUrl : value;

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidOperationException(
                    "PLAYWRIGHT_BASE_URL must be an absolute HTTP or HTTPS URL.");
            }

            return baseUrl.TrimEnd('/') + "/";
        }
    }
}
