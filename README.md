# Student Management System – Assignment 2
**ASP.NET Core Web API + Entity Framework Core (Code First) + SQL Server + React**

Tools: Visual Studio 2022, .NET 9, SQL Server, Node.js 18+, Git + GitHub, Google Chrome (or Edge).

## Solution structure
| Project | Purpose |
|---|---|
| `StudentManagementEF.API` | Web API, EF Core Code First (DbContext, Fluent API, Data Annotations, seed data, migrations), JWT auth |
| `StudentManagementEF.Tests` | **xUnit + Moq** backend unit tests |
| `StudentManagementEF.UI` | **React** (Vite) frontend + **Jest / React Testing Library** tests. Also an ASP.NET static host for IIS Express |
| `StudentManagementEF.SeleniumTests` | **Selenium WebDriver (C#, xUnit)** end-to-end tests |

## 1. One-time setup

### 1.1 Connection string
Edit `StudentManagementEF.API/appsettings.json` -> `ConnectionStrings:DefaultConnection`
(default points to `Server=PSILENL153;Database=StudentManagementEFDB`; change the server name if needed).

### 1.2 JWT secret (User Secrets – never commit the key)
```powershell
cd StudentManagementEF.API
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YOUR-UNIQUE-SECRET-KEY-AT-LEAST-32-CHARACTERS"
```

### 1.3 Create the database with EF Migrations (Code First)
Open the solution in Visual Studio -> **Tools > NuGet Package Manager > Package Manager Console**.
Set **Default project = StudentManagementEF.API** and **Startup project = StudentManagementEF.API**, then run:
```powershell
Add-Migration InitialCreate
Update-Database
```
This generates the `Migrations` folder and creates `StudentManagementEFDB` with the `Accounts` and
`Students` tables plus 3 seeded students.  
(Command-line alternative: `dotnet tool install --global dotnet-ef`, then
`dotnet ef migrations add InitialCreate` and `dotnet ef database update` inside `StudentManagementEF.API`.)

Other migration commands: `Remove-Migration`, `Update-Database <MigrationName>`.
In Development the API also applies pending migrations automatically at startup.

### 1.4 Install frontend packages
```powershell
cd StudentManagementEF.UI
npm install
```

## 2. Run the application
1. **API:** in Visual Studio choose the **https** profile of `StudentManagementEF.API` and press F5
   -> `https://localhost:7314`. (Trust the dev certificate if Visual Studio asks.)
2. **React UI:** in `StudentManagementEF.UI` run `npm run dev` -> `http://localhost:5173`.
3. Register a **Teacher** and a **Student** and compare the two dashboards.

Roles: **Student = read only**, **Teacher = full CRUD** (enforced on the API with `[Authorize(Roles = "Teacher")]`
and in the UI by hiding the controls). Passwords are hashed (ASP.NET Core Identity `PasswordHasher`).

## 3. Run the tests

### 3.1 Backend unit tests (xUnit + Moq)
```powershell
dotnet test StudentManagementEF.Tests
```
(or Visual Studio: Test > Run All Tests). 50+ test cases covering CRUD with valid input, null/invalid values,
exception handling (`DbUpdateException`, generic exceptions), role-based access (Student denied / Teacher allowed
on Create-Update-Delete), the JWT and password services, and the EF repository (in-memory provider).
The controllers are tested with the repository layer mocked by Moq, so no database is touched.

### 3.2 Frontend unit tests (Jest + React Testing Library)
```powershell
cd StudentManagementEF.UI
npm test
```
Covers successful API responses, error/failure responses, and role-based UI visibility (Student vs Teacher)
for `Dashboard`, `Login`, `Register`, `studentService`, `authService` and the error helper.
HTTP calls are mocked with Jest mocks (no real API needed).

### 3.3 Selenium E2E tests (C# + Selenium WebDriver + xUnit)
Start the **API** and the **React UI** first (section 2), then:
```powershell
dotnet test StudentManagementEF.SeleniumTests
```
Chrome opens and drives the real app. Optional environment variables:
`HEADLESS=1` (no window), `BROWSER=edge`, `UI_BASE_URL`, `API_BASE_URL`.
The matching browser driver is downloaded automatically by Selenium Manager on first run (internet needed once).
Each test registers its own unique users, so the tests can be re-run any number of times.

| Required coverage | Test |
|---|---|
| User registration (Student and Teacher) | `Registration_StudentAndTeacher_ShowsSuccessMessage`, `Registration_WithExistingEmail_ShowsError` |
| Login + JWT session validation | `Login_ValidCredentials_ShowsDashboard_AndStoresJwtToken`, `Login_InvalidCredentials_...`, `Session_Persists_AfterPageRefresh` |
| Teacher full CRUD via UI | `Teacher_CanCreateUpdateAndDeleteStudent` |
| Student read-only access | `Student_HasReadOnlyAccess_NoCrudControls`, `Student_CannotCreateStudentDirectlyViaApi_GetsForbidden` |
| Logout | `Logout_ReturnsToLoginPage_AndClearsSession` |

Best practice from the assignment: run unit tests first, then Selenium as the final validation layer.

## 4. Deployment on IIS Express (local)
1. **API:** select the **IIS Express** profile in `StudentManagementEF.API` and run it
   (`http://localhost:55680`, https `44336`). Or publish: right-click project > Publish > Folder.
2. **UI:** build the React app, which writes the production files into `StudentManagementEF.UI/wwwroot`:
   ```powershell
   cd StudentManagementEF.UI
   npm run build
   ```
   Then select the **IIS Express** profile of `StudentManagementEF.UI` and run it (`http://localhost:55690`).
3. If the API is hosted on another URL, update `API_BASE_URL` in `StudentManagementEF.UI/src/config.js` and rebuild.

## 5. Git + GitHub
```powershell
git init
git add .
git commit -m "Assignment 2: EF Core Code First + React + Selenium"
git branch -M main
git remote add origin <your-repo-url>
git push -u origin main
```
Check out / pull on another machine with `git clone <url>` and `git pull`.

## Troubleshooting
- **"Jwt:Key is not configured"** -> run the `dotnet user-secrets set` command (1.2).
- **"Invalid object name 'Students'"** -> run `Add-Migration InitialCreate` + `Update-Database` (1.3).
- **Browser shows network / CORS / certificate error** -> make sure the API https profile is running and the
  dev certificate is trusted (`dotnet dev-certs https --trust`).
- **Selenium: "API/React UI is not reachable"** -> start both apps before running the Selenium tests.
