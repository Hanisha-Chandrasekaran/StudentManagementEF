namespace StudentManagementEF.SeleniumTests
{
    /// <summary>Environment-variable overrides so the tests can run on any machine.</summary>
    public static class TestSettings
    {
        // React dev server (npm run dev)
        public static string UiBaseUrl =>
            (Environment.GetEnvironmentVariable("UI_BASE_URL") ?? "http://localhost:5173").TrimEnd('/');

        // ASP.NET Core API (https profile)
        public static string ApiBaseUrl =>
            (Environment.GetEnvironmentVariable("API_BASE_URL") ?? "https://localhost:7314/api").TrimEnd('/');

        // chrome (default) | edge
        public static string Browser =>
            (Environment.GetEnvironmentVariable("BROWSER") ?? "chrome").ToLowerInvariant();

        // set HEADLESS=1 to run without opening a browser window
        public static bool Headless =>
            Environment.GetEnvironmentVariable("HEADLESS") == "1";

        public const string TestPassword = "Password@123";
    }
}
