using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;

namespace StudentManagementEF.SeleniumTests
{
    /// <summary>
    /// Creates a ChromeDriver (default) or EdgeDriver. Selenium Manager (built into
    /// Selenium 4.6+) downloads the matching driver automatically on first run.
    /// </summary>
    public static class DriverFactory
    {
        public static IWebDriver Create()
        {
            IWebDriver driver;

            if (TestSettings.Browser == "edge")
            {
                var options = new EdgeOptions { AcceptInsecureCertificates = true };
                options.AddArgument("--window-size=1400,1000");
                if (TestSettings.Headless) options.AddArgument("--headless=new");
                driver = new EdgeDriver(options);
            }
            else
            {
                var options = new ChromeOptions { AcceptInsecureCertificates = true };
                options.AddArgument("--window-size=1400,1000");
                options.AddArgument("--ignore-certificate-errors");
                if (TestSettings.Headless) options.AddArgument("--headless=new");
                driver = new ChromeDriver(options);
            }

            driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(20);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            return driver;
        }
    }
}
