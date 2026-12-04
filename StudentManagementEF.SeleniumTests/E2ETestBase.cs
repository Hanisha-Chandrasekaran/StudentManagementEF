using System.Net.Http;
using OpenQA.Selenium;

namespace StudentManagementEF.SeleniumTests
{
    /// <summary>Shared browser helpers: waits, typing, clicking and common UI flows.</summary>
    public abstract class E2ETestBase : IDisposable
    {
        protected readonly IWebDriver Driver;

        protected E2ETestBase()
        {
            EnsureAppIsRunning();
            Driver = DriverFactory.Create();
        }

        public void Dispose()
        {
            try { Driver.Quit(); } catch { /* ignore */ }
            Driver.Dispose();
            GC.SuppressFinalize(this);
        }

        // ------------------------------------------------------------------
        //  Pre-flight check: friendly error if the app is not started
        // ------------------------------------------------------------------
        private static void EnsureAppIsRunning()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            };
            using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(8) };

            CheckReachable(http, TestSettings.UiBaseUrl,
                "React UI is not reachable. In StudentManagementEF.UI run: npm run dev");
            CheckReachable(http, TestSettings.ApiBaseUrl + "/students",
                "API is not reachable. Start StudentManagementEF.API (https profile) first.");
        }

        private static void CheckReachable(HttpClient http, string url, string help)
        {
            try
            {
                // Any HTTP status (even 401) proves the server is up.
                http.GetAsync(url).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"{help}  (tried {url}: {ex.Message})", ex);
            }
        }

        // ------------------------------------------------------------------
        //  Locators / waits
        // ------------------------------------------------------------------
        protected static By ByTestId(string testId) => By.CssSelector($"[data-testid='{testId}']");

        protected T WaitUntil<T>(Func<T?> condition, string description, int seconds = 15) where T : class
        {
            var deadline = DateTime.UtcNow.AddSeconds(seconds);
            Exception? last = null;

            while (DateTime.UtcNow < deadline)
            {
                try
                {
                    var result = condition();
                    if (result != null) return result;
                }
                catch (WebDriverException ex) { last = ex; }      // not found / stale element
                catch (InvalidOperationException ex) { last = ex; }

                Thread.Sleep(200);
            }

            throw new TimeoutException($"Timed out after {seconds}s waiting for: {description}", last);
        }

        protected void WaitUntilTrue(Func<bool> condition, string description, int seconds = 15)
        {
            WaitUntil<object>(() => condition() ? new object() : null, description, seconds);
        }

        protected IWebElement WaitVisible(string testId, int seconds = 15)
        {
            return WaitUntil(() =>
            {
                var element = Driver.FindElements(ByTestId(testId)).FirstOrDefault();
                return element != null && element.Displayed ? element : null;
            }, $"element [{testId}] to be visible", seconds);
        }

        protected bool Exists(string testId) => Driver.FindElements(ByTestId(testId)).Count > 0;

        protected string TextOf(string testId)
        {
            try { return Driver.FindElements(ByTestId(testId)).FirstOrDefault()?.Text ?? ""; }
            catch (WebDriverException) { return ""; }
        }

        // ------------------------------------------------------------------
        //  Interaction helpers (React-friendly)
        // ------------------------------------------------------------------

        /// <summary>
        /// Sets an input's value the way React expects (native setter + 'input' event).
        /// Works reliably for text, email, password, number and date inputs.
        /// </summary>
        protected void SetValue(string testId, string value)
        {
            var element = WaitVisible(testId);
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                @"var el = arguments[0];
                  var setter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
                  setter.call(el, arguments[1]);
                  el.dispatchEvent(new Event('input', { bubbles: true }));",
                element, value);
        }

        protected void Click(string testId) => WaitVisible(testId).Click();

        protected void SelectOption(string testId, string value)
        {
            WaitVisible(testId)
                .FindElement(By.CssSelector($"option[value='{value}']"))
                .Click();
        }

        protected void AcceptConfirmDialog()
        {
            var alert = WaitUntil<IAlert>(() =>
            {
                try { return Driver.SwitchTo().Alert(); }
                catch (NoAlertPresentException) { return null; }
            }, "browser confirm dialog");

            alert.Accept();
        }

        protected IWebElement? FindRow(string text)
        {
            try
            {
                return Driver.FindElements(ByTestId("student-row"))
                             .FirstOrDefault(r => r.Text.Contains(text));
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        }

        protected string? SessionToken() =>
            (string?)((IJavaScriptExecutor)Driver).ExecuteScript("return window.sessionStorage.getItem('token');");

        // ------------------------------------------------------------------
        //  Reusable UI flows
        // ------------------------------------------------------------------
        protected static string UniqueEmail(string prefix) => $"{prefix}_{Guid.NewGuid():N}@test.com";

        protected void OpenApp()
        {
            Driver.Navigate().GoToUrl(TestSettings.UiBaseUrl);
            WaitVisible("register-submit");
        }

        protected void RegisterViaUi(string name, string designation, string email, string password)
        {
            SetValue("register-name", name);
            SetValue("register-dob", "2000-01-15");
            SelectOption("register-designation", designation);
            SetValue("register-email", email);
            SetValue("register-password", password);
            Click("register-submit");

            WaitUntilTrue(() => TextOf("register-message").Contains("Registration successful"),
                "registration success message");
        }

        protected void LoginViaUi(string email, string password)
        {
            SetValue("login-email", email);
            SetValue("login-password", password);
            Click("login-submit");
        }

        /// <summary>Registers a new account, logs in and waits for the dashboard.</summary>
        protected string RegisterAndLogin(string designation)
        {
            var email = UniqueEmail(designation.ToLowerInvariant());

            OpenApp();
            RegisterViaUi($"E2E {designation}", designation, email, TestSettings.TestPassword);
            LoginViaUi(email, TestSettings.TestPassword);
            WaitVisible("dashboard-heading");

            return email;
        }
    }
}
