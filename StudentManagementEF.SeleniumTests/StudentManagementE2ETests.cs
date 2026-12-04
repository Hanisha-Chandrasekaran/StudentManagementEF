using OpenQA.Selenium;

namespace StudentManagementEF.SeleniumTests
{
    /// <summary>
    /// End-to-end tests: real browser -> React UI -> ASP.NET Core API -> SQL Server.
    /// Prerequisites: API running (https profile) and React UI running (npm run dev).
    /// </summary>
    public class StudentManagementE2ETests : E2ETestBase
    {
        // ------------------------------------------------------------------
        // 1. User registration flow (Student and Teacher)
        // ------------------------------------------------------------------

        [Fact]
        public void Registration_StudentAndTeacher_ShowsSuccessMessage()
        {
            OpenApp();

            RegisterViaUi("E2E Student", "Student", UniqueEmail("student"), TestSettings.TestPassword);
            Assert.Contains("Registration successful", TextOf("register-message"));

            RegisterViaUi("E2E Teacher", "Teacher", UniqueEmail("teacher"), TestSettings.TestPassword);
            Assert.Contains("Registration successful", TextOf("register-message"));
        }

        [Fact]
        public void Registration_WithExistingEmail_ShowsError()
        {
            var email = UniqueEmail("duplicate");
            OpenApp();
            RegisterViaUi("First User", "Student", email, TestSettings.TestPassword);

            // Register the same email again
            SetValue("register-name", "Second User");
            SetValue("register-dob", "1999-05-20");
            SetValue("register-email", email);
            SetValue("register-password", TestSettings.TestPassword);
            Click("register-submit");

            WaitUntilTrue(() => TextOf("register-message").Contains("already registered"),
                "duplicate-email error message");
        }

        // ------------------------------------------------------------------
        // 2. Login and JWT token-based session validation
        // ------------------------------------------------------------------

        [Fact]
        public void Login_ValidCredentials_ShowsDashboard_AndStoresJwtToken()
        {
            RegisterAndLogin("Student");

            Assert.Equal("Student", WaitVisible("role-badge").Text);

            var token = SessionToken();
            Assert.False(string.IsNullOrEmpty(token));
            Assert.Equal(3, token!.Split('.').Length);   // header.payload.signature = JWT
        }

        [Fact]
        public void Login_InvalidCredentials_ShowsErrorAndNoToken()
        {
            OpenApp();

            LoginViaUi(UniqueEmail("nobody"), "WrongPassword@1");

            WaitUntilTrue(() => TextOf("login-error").Contains("Invalid email or password"),
                "invalid-login error message");
            Assert.True(string.IsNullOrEmpty(SessionToken()));
            Assert.False(Exists("dashboard-heading"));
        }

        [Fact]
        public void Session_Persists_AfterPageRefresh()
        {
            RegisterAndLogin("Teacher");

            Driver.Navigate().Refresh();

            Assert.Equal("Teacher", WaitVisible("role-badge").Text);
        }

        // ------------------------------------------------------------------
        // 3. Teacher performing full CRUD operations via the UI
        // ------------------------------------------------------------------

        [Fact]
        public void Teacher_CanCreateUpdateAndDeleteStudent()
        {
            RegisterAndLogin("Teacher");
            Assert.Equal("Teacher", WaitVisible("role-badge").Text);
            WaitVisible("student-form");

            var unique = Guid.NewGuid().ToString("N")[..8];
            var studentName = $"E2E Student {unique}";

            // ---- CREATE ----
            SetValue("form-name", studentName);
            SetValue("form-age", "22");
            SetValue("form-email", $"e2e_{unique}@example.com");
            SetValue("form-course", "Selenium 101");
            Click("form-submit");

            var row = WaitUntil(() => FindRow(studentName), "new student row to appear");
            Assert.Contains("Selenium 101", row.Text);
            WaitUntilTrue(() => TextOf("dashboard-message").Contains("added successfully"),
                "'added' success message");

            // ---- READ (row is visible in the table, count > 0) ----
            Assert.True(int.Parse(TextOf("students-count")) >= 1);

            // ---- UPDATE ----
            WaitUntil(() => FindRow(studentName), "row before edit")
                .FindElement(ByTestId("edit-button")).Click();

            WaitUntilTrue(() => Driver.FindElement(ByTestId("form-name")).GetAttribute("value") == studentName,
                "form to be pre-filled for editing");
            Assert.Contains("Update Student", Driver.FindElement(ByTestId("form-submit")).Text);

            SetValue("form-course", "Updated Course");
            Click("form-submit");

            WaitUntilTrue(() => FindRow(studentName)?.Text.Contains("Updated Course") == true,
                "row to show the updated course");

            // ---- DELETE ----
            WaitUntil(() => FindRow(studentName), "row before delete")
                .FindElement(ByTestId("delete-button")).Click();
            AcceptConfirmDialog();

            WaitUntilTrue(() => FindRow(studentName) == null, "row to be removed after delete");
        }

        // ------------------------------------------------------------------
        // 4. Student verifying read-only access (create/update/delete hidden)
        // ------------------------------------------------------------------

        [Fact]
        public void Student_HasReadOnlyAccess_NoCrudControls()
        {
            RegisterAndLogin("Student");

            Assert.Equal("Student", WaitVisible("role-badge").Text);
            WaitVisible("student-table");

            // Seeded records are visible (read access works)
            WaitUntilTrue(() => Driver.FindElements(ByTestId("student-row")).Count > 0,
                "student records to load");

            // Create / update / delete controls are not in the page
            Assert.False(Exists("student-form"));
            Assert.False(Exists("edit-button"));
            Assert.False(Exists("delete-button"));
            // (header text is upper-cased by CSS, so compare case-insensitively)
            Assert.DoesNotContain("actions", WaitVisible("student-table").Text, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void Student_CannotCreateStudentDirectlyViaApi_GetsForbidden()
        {
            RegisterAndLogin("Student");

            // Bypass the UI: try to POST with the student's own JWT. The API must refuse.
            var status = (long)((IJavaScriptExecutor)Driver).ExecuteAsyncScript(@"
                var done = arguments[arguments.length - 1];
                fetch(arguments[0], {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': 'Bearer ' + window.sessionStorage.getItem('token')
                    },
                    body: JSON.stringify({ name: 'Hacker', age: 20, email: 'hacker@example.com', course: 'None' })
                }).then(function (r) { done(r.status); })
                  .catch(function () { done(-1); });",
                TestSettings.ApiBaseUrl + "/students");

            Assert.Equal(403L, status);
        }

        // ------------------------------------------------------------------
        // 5. Logout flow
        // ------------------------------------------------------------------

        [Fact]
        public void Logout_ReturnsToLoginPage_AndClearsSession()
        {
            RegisterAndLogin("Student");
            Assert.False(string.IsNullOrEmpty(SessionToken()));

            Click("logout-button");

            WaitVisible("login-submit");
            Assert.Contains("logged out", TextOf("logout-notice"));
            Assert.True(string.IsNullOrEmpty(SessionToken()));
            Assert.False(Exists("dashboard-heading"));
        }
    }
}
